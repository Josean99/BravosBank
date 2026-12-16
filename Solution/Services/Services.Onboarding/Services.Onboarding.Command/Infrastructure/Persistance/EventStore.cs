using Services.Onboarding.Command.Infrastructure.Persistance.Interfaces;
using Services.Onboarding.Command.Infrastructure.Repositories.Interfaces;
using Shared.EventSourcing.Communications.Events;
using Shared.EventSourcing.Persistance;
using Shared.EventSourcing.Persistance.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Onboarding.Command.Infrastructure.Persistance
{
    public class EventStore(IEventModelRepository eventModelRepository, IUnitOfWork unitOfWork) : IEventStore
    {
        private readonly IEventModelRepository _eventModelRepository = eventModelRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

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
            if (!_unitOfWork.HasActiveTransaction)
            {
                throw new InvalidOperationException("Events must be saved inside a transaction. Make sure the request implements ICommand<T>");
            }

            var eventStream = await _eventModelRepository.FilterByAsync(doc => doc.AggregateIdentifier == aggregateId, cancellationToken);
            if (eventStream.Any() && expectedVersion != -1 && eventStream.Max(e => e.Version) != expectedVersion)
            {
                throw new Exception("Concurrency conflict");
            }
            var version = expectedVersion;
            foreach (var @event in events)
            {
                version++;
                @event.Version = version;
                await AddDomainEventAsync(aggregateId, @event, cancellationToken);
            }
        }

        private async Task AddDomainEventAsync(string aggregateId, DomainEvent @event, CancellationToken cancellationToken)
        {
            var eventModel = new DomainEventModel
            {
                AggregateIdentifier = aggregateId,
                EventData = @event,
                Version = @event.Version,
                EventType = @event.GetType().Name,
                TimeStamp = DateTime.UtcNow
            };
            await _eventModelRepository.InsertOneAsync(eventModel, cancellationToken);
        }
    }
}
