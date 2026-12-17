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
    /// Reads the pending integration events from the outbox and publishes them to Kafka (at-least-once delivery).
    /// An aggregate with a Failed event is stopped until that event is set back to Pending, so its events are never published out of order.
    /// </summary>
    public sealed class IntegrationEventRelay(IServiceScopeFactory scopeFactory, IOptions<IntegrationEventRelaySettings> integrationEventRelaySettings, ILogger<IntegrationEventRelay> logger) : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
        private readonly IntegrationEventRelaySettings _integrationEventRelaySettings = integrationEventRelaySettings.Value;
        private readonly ILogger<IntegrationEventRelay> _logger = logger;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(_integrationEventRelaySettings.PollingInterval);
            try
            {
                do
                {
                    try
                    {
                        // Aggregates that fail are left out until the next tick, so they don't block the others
                        var stoppedAggregates = await GetAggregatesWithFailedEventsAsync(stoppingToken);
                        while (await PublishPendingEventsAsync(stoppedAggregates, stoppingToken))
                        {
                        }
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        _logger.LogError(ex, "Integration event relay iteration failed");
                    }
                }
                while (await timer.WaitForNextTickAsync(stoppingToken));
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
            }
        }

        private async Task<HashSet<string>> GetAggregatesWithFailedEventsAsync(CancellationToken cancellationToken)
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var repository = scope.ServiceProvider.GetRequiredService<IIntegrationEventRepository>();
            return [.. await repository.GetAggregatesWithFailedEventsAsync(cancellationToken)];
        }

        /// <returns>True if there may be more pending events to publish right now</returns>
        private async Task<bool> PublishPendingEventsAsync(HashSet<string> stoppedAggregates, CancellationToken cancellationToken)
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var repository = scope.ServiceProvider.GetRequiredService<IIntegrationEventRepository>();
            var producer = scope.ServiceProvider.GetRequiredService<IEventProducer>();

            var pendingEvents = await repository.GetPendingAsync(_integrationEventRelaySettings.BatchSize, stoppedAggregates, cancellationToken);

            // Different aggregates are published in parallel, events of the same aggregate one by one
            var results = await Task.WhenAll(pendingEvents
                .GroupBy(x => x.AggregateIdentifier)
                .Select(async aggregateEvents => new
                {
                    AggregateIdentifier = aggregateEvents.Key,
                    Succeeded = await PublishAggregateEventsAsync(aggregateEvents, repository, producer, cancellationToken)
                }));

            foreach (var failed in results.Where(x => !x.Succeeded))
            {
                stoppedAggregates.Add(failed.AggregateIdentifier);
            }

            // If everything fails (Kafka is down) wait for the next tick
            return pendingEvents.Count == _integrationEventRelaySettings.BatchSize && results.Any(x => x.Succeeded);
        }

        private async Task<bool> PublishAggregateEventsAsync(IEnumerable<IntegrationEventModel> aggregateEvents, IIntegrationEventRepository repository, IEventProducer producer, CancellationToken cancellationToken)
        {
            // Version goes first because the clocks of two API instances may differ
            foreach (var eventModel in aggregateEvents.OrderBy(x => x.AggregateVersion).ThenBy(x => x.TimeStamp).ThenBy(x => x.Id))
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    await producer.ProduceIntegrationEventAsync(eventModel.Topic, eventModel.AggregateIdentifier, eventModel.EventData);
                    await repository.MarkAsPublishedAsync(eventModel.Id, cancellationToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    var isFinalAttempt = eventModel.Attempts + 1 >= _integrationEventRelaySettings.MaxAttempts;
                    await repository.RegisterFailedAttemptAsync(eventModel.Id, ex.Message, isFinalAttempt, cancellationToken);
                    _logger.LogError(ex, "Failed to publish integration event {EventId} ({EventType}). Attempt {Attempt}/{MaxAttempts}",
                        eventModel.EventData.Id, eventModel.EventType, eventModel.Attempts + 1, _integrationEventRelaySettings.MaxAttempts);

                    if (isFinalAttempt)
                    {
                        _logger.LogCritical("Aggregate {AggregateId} is stopped: integration event {EventId} needs to be reviewed and set back to Pending",
                            eventModel.AggregateIdentifier, eventModel.EventData.Id);
                    }

                    // Stop this aggregate so its following events are not published before this one
                    return false;
                }
            }
            return true;
        }
    }
}
