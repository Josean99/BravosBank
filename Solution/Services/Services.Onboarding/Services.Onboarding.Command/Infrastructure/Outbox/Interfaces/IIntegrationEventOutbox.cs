using Shared.EventSourcing.Communications.Events;

namespace Services.Onboarding.Command.Infrastructure.Outbox.Interfaces
{
    public interface IIntegrationEventOutbox
    {
        Task AddAsync(string aggregateId, IEnumerable<DomainEvent> domainEvents, CancellationToken cancellationToken);
    }
}
