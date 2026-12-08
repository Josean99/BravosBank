using Shared.EventSourcing.Communications.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Onboarding.Command.Infrastructure.Persistance.Interfaces
{
    public interface IIntegrationEventPublisher
    {
        Task PublishEventsAsync(string aggregateId, IEnumerable<IntegrationEvent> events, CancellationToken cancellationToken);
    }
}
