using EventSourcing.Common.Communications.Producers.Interfaces;
using Services.Onboarding.Command.Infrastructure.Persistance.Interfaces;
using Services.Onboarding.Domain.Aggregates;
using Shared.EventSourcing.Communications.Events;
using Shared.EventSourcing.Persistance;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Onboarding.Command.Infrastructure.EventSourcings
{
    public class OnboardingCommunicationHandler(IEventStore eventStore) : IIntegrationEventHandler
    {
        private readonly IIntegrationEventPublisher _eventStore = eventStore;
        public async Task<OnboardingAggregate> GetByIdAsync(string aggregateId, CancellationToken cancellationToken)
        {
            var aggregate = new OnboardingAggregate();
            var events = await _eventStore.GetEventsAsync(aggregateId, cancellationToken);
            if (events is null || !events.Any())
            {
                return aggregate;
            }
            aggregate.ReplayEvents(events);

            aggregate.Version = events.Max(e => e.Version);

            return aggregate;
        }

        public Task PublishIntegrationEventAsync(AggregateRoot aggregate, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public async Task SaveAsync(AggregateRoot aggregate, CancellationToken cancellationToken)
        {
            await _eventStore.SaveEventsAsync(aggregate.Id, aggregate.GetUncommittedChanges(), aggregate.Version, cancellationToken);

            aggregate.MarkChangesAsCommitted();
        }
    }
}
