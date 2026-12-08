using Shared.EventSourcing.Communications.Events;
using Shared.EventSourcing.Communications.Events.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Onboarding.Command.Infrastructure.Persistance.Interfaces
{
    public interface IEventStore
    {
        Task SaveEventsAsync(string aggregateId, IEnumerable<DomainEvent> events, int expectedVersion, CancellationToken cancellationToken);
        Task<List<DomainEvent>> GetEventsAsync(string aggregateId, CancellationToken cancellationToken);
    }
}
