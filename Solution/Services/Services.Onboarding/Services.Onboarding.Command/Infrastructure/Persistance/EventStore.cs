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
    public class EventStore(IEventModelRepository eventModelRepository, IEventTopicFactory eventTopicFactory, IEventProducer eventProducer) : IEventStore
    {
        private readonly IEventModelRepository _eventModelRepository = eventModelRepository;
        private readonly IEventTopicFactory _eventTopicFactory = eventTopicFactory;
        private readonly IEventProducer _eventProducer = eventProducer;
        public async Task<List<DomainEvent>> GetEventsAsync(string aggregateId, CancellationToken cancellationToken)
        {
            var eventStream = await _eventModelRepository.FilterByAsync(doc => doc.AggregateIdentifier == aggregateId, cancellationToken);
            if (eventStream is null || !eventStream.Any())
            {
                throw new Exception("Aggregate not found");
            }
            return eventStream.OrderBy(e => e.Version).Select(e => e.EventData).ToList()!; // note: que hace esta exclamacion?
        }

        public async Task SaveEventsAsync(string aggregateId, IEnumerable<DomainEvent> events, int expectedVersion, CancellationToken cancellationToken)
        {
            var eventStream = await _eventModelRepository.FilterByAsync(doc => doc.AggregateIdentifier == aggregateId, cancellationToken);
            if (eventStream.Any() && expectedVersion != -1 && eventStream.Last().Version != expectedVersion)
            {
                throw new Exception("Concurrency conflict");
            }
            var version = expectedVersion;
            foreach (var @event in events)
            {
                version++;
                @event.Version = version;
                var eventType = @event.GetType().Name;
                var eventModel = new DomainEventModel
                {
                    AggregateIdentifier = aggregateId,
                    EventData = @event,
                    Version = version,
                    EventType = eventType,
                    TimeStamp = DateTime.UtcNow
                };
                await AddEventStore(eventModel, cancellationToken);

                var topic = _eventTopicFactory.GetTopic(@event) ?? throw new Exception("Topic not found");
                await _eventProducer.ProduceDomainEventAsync(topic, @event);
            }
        }

        private async Task AddEventStore(DomainEventModel eventModel, CancellationToken cancellationToken)
        {
            IClientSessionHandle session = await _eventModelRepository.BeginSessionAsync(cancellationToken);
            try
            {
                _eventModelRepository.BeginTransaction(session);
                await _eventModelRepository.InsertOneAsync(eventModel, session, cancellationToken);
                await _eventModelRepository.CommitTransactionAsync(session, cancellationToken);
                _eventModelRepository.DisposeSession(session);
            }
            catch (Exception)
            {
                await _eventModelRepository.RollBackTransactionAsync(session, cancellationToken);
                _eventModelRepository.DisposeSession(session);
            }
        }
    }
}
