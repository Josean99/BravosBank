using EventSourcing.Common.Communications.Producers.Interfaces;
using Services.Onboarding.Command.Infrastructure.Outbox.Interfaces;
using Services.Onboarding.Command.Infrastructure.Persistance.Interfaces;
using Services.Onboarding.Domain.Aggregates;
using Shared.EventSourcing.Persistance;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Onboarding.Command.Infrastructure.EventSourcings
{
    public class OnboardingEventSourcingHandler(IEventStore eventStore, IIntegrationEventOutbox integrationEventOutbox) : IEventSourcingHandler<OnboardingAggregate>
    {
        private readonly IEventStore _eventStore = eventStore;
        private readonly IIntegrationEventOutbox _integrationEventOutbox = integrationEventOutbox;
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

        public async Task SaveAsync(AggregateRoot aggregate, CancellationToken cancellationToken)
        {
            // Copy the changes: MarkChangesAsCommitted clears the aggregate's list
            var changes = aggregate.GetUncommittedChanges().ToList();

            await _eventStore.SaveEventsAsync(aggregate.Id, changes, aggregate.Version, cancellationToken);
            await _integrationEventOutbox.AddAsync(aggregate.Id, changes, cancellationToken);

            aggregate.MarkChangesAsCommitted();
        }
    }
}
