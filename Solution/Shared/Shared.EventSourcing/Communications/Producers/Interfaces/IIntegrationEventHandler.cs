using Shared.EventSourcing.Persistance;

namespace EventSourcing.Common.Communications.Producers.Interfaces
{
    public interface IIntegrationEventHandler
    {
        Task PublishIntegrationEventAsync(AggregateRoot aggregate, CancellationToken cancellationToken);
    }
}
