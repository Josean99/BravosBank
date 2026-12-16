using Services.Onboarding.Command.Infrastructure.Outbox.Interfaces;
using Services.Onboarding.Command.Infrastructure.Repositories.Interfaces;
using Shared.EventSourcing.Communications.Events;
using Shared.EventSourcing.Persistance;
using Shared.EventSourcing.Persistance.Repositories.Interfaces;

namespace Services.Onboarding.Command.Infrastructure.Outbox
{
    /// <summary>
    /// Translates domain events into integration events and stores them in the outbox, to be published later by OutboxRelay
    /// </summary>
    public class IntegrationEventOutbox(
        IIntegrationEventRepository integrationEventRepository,
        IIntegrationEventMapper integrationEventMapper,
        IEventTopicFactory eventTopicFactory,
        IUnitOfWork unitOfWork) : IIntegrationEventOutbox
    {
        private readonly IIntegrationEventRepository _integrationEventRepository = integrationEventRepository;
        private readonly IIntegrationEventMapper _integrationEventMapper = integrationEventMapper;
        private readonly IEventTopicFactory _eventTopicFactory = eventTopicFactory;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task AddAsync(string aggregateId, IEnumerable<DomainEvent> domainEvents, CancellationToken cancellationToken)
        {
            // Must be stored in the same transaction as the domain events
            if (!_unitOfWork.HasActiveTransaction)
            {
                throw new InvalidOperationException("Integration events must be stored inside a transaction. Make sure the request implements ICommand<T>");
            }

            foreach (var domainEvent in domainEvents)
            {
                foreach (var integrationEvent in _integrationEventMapper.Map(domainEvent))
                {
                    var eventModel = new IntegrationEventModel
                    {
                        EventId = integrationEvent.Id,
                        AggregateIdentifier = aggregateId,
                        Topic = _eventTopicFactory.GetTopic(integrationEvent),
                        EventType = integrationEvent.GetType().Name,
                        EventData = integrationEvent,
                        Status = OutboxStatus.Pending,
                        TimeStamp = DateTime.UtcNow
                    };
                    await _integrationEventRepository.InsertOneAsync(eventModel, cancellationToken);
                }
            }
        }
    }
}
