using EventSourcing.Common.Communications.Producers.Interfaces;
using MongoDB.Driver;
using Services.Onboarding.Command.Infrastructure.Persistance.Interfaces;
using Services.Onboarding.Command.Infrastructure.Repositories.Interfaces;
using Shared.EventSourcing.Communications.Events;
using Shared.EventSourcing.Persistance;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Onboarding.Command.Infrastructure.Persistance
{
    internal class IntegrationEventPublisher(IIntegrationEventRepository integrationEventRepository, IEventTopicFactory eventTopicFactory, IEventProducer eventProducer) : IIntegrationEventPublisher
    {
        private readonly IIntegrationEventRepository _integrationEventRepository = integrationEventRepository;
        private readonly IEventTopicFactory _eventTopicFactory = eventTopicFactory;
        private readonly IEventProducer _eventProducer = eventProducer;

        public async Task PublishEventsAsync(string aggregateId, IEnumerable<IntegrationEvent> events, CancellationToken cancellationToken)
        {
            foreach (var @event in events)
            {
                var eventType = @event.GetType().Name;
                var eventModel = new IntegrationEventModel
                {
                    AggregateIdentifier = aggregateId,
                    EventData = @event,
                    EventType = eventType,
                    TimeStamp = DateTime.UtcNow
                };
                await AddEventStore(eventModel, cancellationToken);

                var topic = _eventTopicFactory.GetTopic(@event) ?? throw new Exception("Topic not found");
                await _eventProducer.ProduceIntegrationEventAsync(topic, @event);
            }
        }

        private async Task AddEventStore(IntegrationEventModel eventModel, CancellationToken cancellationToken)
        {
            IClientSessionHandle session = await _integrationEventRepository.BeginSessionAsync(cancellationToken);
            try
            {
                _integrationEventRepository.BeginTransaction(session);
                await _integrationEventRepository.InsertOneAsync(eventModel, session, cancellationToken);
                await _integrationEventRepository.CommitTransactionAsync(session, cancellationToken);
                _integrationEventRepository.DisposeSession(session);
            }
            catch (Exception)
            {
                await _integrationEventRepository.RollBackTransactionAsync(session, cancellationToken);
                _integrationEventRepository.DisposeSession(session);
            }
        }
    }
}
