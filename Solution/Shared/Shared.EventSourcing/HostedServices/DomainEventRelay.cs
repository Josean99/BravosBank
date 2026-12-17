using EventSourcing.Common.Communications.Producers.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared.EventSourcing.Persistance;
using Shared.EventSourcing.Persistance.Repositories.Interfaces;
using Shared.EventSourcing.Settings;

namespace Shared.EventSourcing.HostedServices
{
    /// <summary>
    /// Reads the pending domain events from the event store and publishes them to the internal Kafka topic (at-least-once delivery).
    /// Consumers must ignore the versions of an aggregate they have already applied.
    /// </summary>
    public sealed class DomainEventRelay(IServiceScopeFactory scopeFactory, IOptions<DomainEventRelaySettings> domainEventRelaySettings, ILogger<DomainEventRelay> logger) : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
        private readonly DomainEventRelaySettings _domainEventRelaySettings = domainEventRelaySettings.Value;
        private readonly ILogger<DomainEventRelay> _logger = logger;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(_domainEventRelaySettings.PollingInterval);
            try
            {
                do
                {
                    try
                    {
                        // Aggregates that fail are left out until the next tick, so they don't block the others
                        var failedAggregates = new HashSet<string>();
                        while (await PublishPendingEventsAsync(failedAggregates, stoppingToken))
                        {
                        }
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        _logger.LogError(ex, "Domain event relay iteration failed");
                    }
                }
                while (await timer.WaitForNextTickAsync(stoppingToken));
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
            }
        }

        /// <returns>True if there may be more events to publish right now</returns>
        private async Task<bool> PublishPendingEventsAsync(HashSet<string> failedAggregates, CancellationToken cancellationToken)
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var repository = scope.ServiceProvider.GetRequiredService<IDomainEventRepository>();
            var producer = scope.ServiceProvider.GetRequiredService<IEventProducer>();

            var events = await repository.GetPendingAsync(_domainEventRelaySettings.BatchSize, failedAggregates, cancellationToken);

            // Different aggregates are published in parallel, events of the same aggregate one by one
            var results = await Task.WhenAll(events
                .GroupBy(x => x.AggregateIdentifier)
                .Select(async aggregateEvents => new
                {
                    AggregateIdentifier = aggregateEvents.Key,
                    Succeeded = await PublishAggregateEventsAsync(aggregateEvents, repository, producer, cancellationToken)
                }));

            foreach (var failed in results.Where(x => !x.Succeeded))
            {
                failedAggregates.Add(failed.AggregateIdentifier);
            }

            // If everything fails (Kafka is down) wait for the next tick
            return events.Count == _domainEventRelaySettings.BatchSize && results.Any(x => x.Succeeded);
        }

        private async Task<bool> PublishAggregateEventsAsync(IEnumerable<DomainEventModel> aggregateEvents, IDomainEventRepository repository, IEventProducer producer, CancellationToken cancellationToken)
        {
            foreach (var eventModel in aggregateEvents.OrderBy(x => x.AggregateVersion))
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    await producer.ProduceDomainEventAsync(_domainEventRelaySettings.Topic, eventModel.AggregateIdentifier, eventModel.EventData);
                    await repository.MarkAsPublishedAsync(eventModel.Id, cancellationToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    // A domain event is never skipped: it is retried until it is published, and its aggregate waits for it
                    _logger.LogError(ex, "Failed to publish domain event {EventType} (aggregate {AggregateId}, version {Version})",
                        eventModel.EventType, eventModel.AggregateIdentifier, eventModel.AggregateVersion);
                    return false;
                }
            }
            return true;
        }
    }
}
