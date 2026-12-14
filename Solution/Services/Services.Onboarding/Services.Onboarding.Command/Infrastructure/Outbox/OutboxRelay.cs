using EventSourcing.Common.Communications.Producers.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Services.Onboarding.Command.Infrastructure.Repositories.Interfaces;
using Shared.EventSourcing.Settings;

namespace Services.Onboarding.Command.Infrastructure.Outbox
{
    /// <summary>
    /// Reads the pending integration events from the outbox and publishes them to Kafka (at-least-once delivery)
    /// </summary>
    public sealed class OutboxRelay(IServiceScopeFactory scopeFactory, IOptions<OutboxSettings> outboxSettings, ILogger<OutboxRelay> logger) : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
        private readonly OutboxSettings _outboxSettings = outboxSettings.Value;
        private readonly ILogger<OutboxRelay> _logger = logger;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(_outboxSettings.PollingInterval);
            try
            {
                do
                {
                    try
                    {
                        await PublishPendingEventsAsync(stoppingToken);
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        _logger.LogError(ex, "Outbox relay iteration failed");
                    }
                }
                while (await timer.WaitForNextTickAsync(stoppingToken));
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
            }
        }

        private async Task PublishPendingEventsAsync(CancellationToken cancellationToken)
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var repository = scope.ServiceProvider.GetRequiredService<IIntegrationEventRepository>();
            var producer = scope.ServiceProvider.GetRequiredService<IEventProducer>();

            var pendingEvents = await repository.GetPendingAsync(_outboxSettings.BatchSize, cancellationToken);
            foreach (var eventModel in pendingEvents)
            {
                try
                {
                    await producer.ProduceIntegrationEventAsync(eventModel.Topic, eventModel.AggregateIdentifier, eventModel.EventData);
                    await repository.MarkAsPublishedAsync(eventModel.Id, cancellationToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    var isFinalAttempt = eventModel.Attempts + 1 >= _outboxSettings.MaxAttempts;
                    await repository.RegisterFailedAttemptAsync(eventModel.Id, ex.Message, isFinalAttempt, cancellationToken);
                    _logger.LogError(ex, "Failed to publish integration event {EventId} ({EventType}). Attempt {Attempt}/{MaxAttempts}",
                        eventModel.EventId, eventModel.EventType, eventModel.Attempts + 1, _outboxSettings.MaxAttempts);

                    // Stop the batch so the following events are not published before this one
                    if (!isFinalAttempt)
                    {
                        break;
                    }
                }
            }
        }
    }
}
