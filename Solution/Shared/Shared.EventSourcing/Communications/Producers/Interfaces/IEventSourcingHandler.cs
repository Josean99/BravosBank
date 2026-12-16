using Shared.EventSourcing.Persistance;

namespace EventSourcing.Common.Communications.Producers.Interfaces
{
    public interface IEventSourcingHandler<T>
    {
        Task<T> GetByIdAsync(string aggregateId, CancellationToken cancellationToken);
        Task SaveAsync(AggregateRoot aggregate, CancellationToken cancellationToken);
    }
}
