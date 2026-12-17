using MongoDB.Bson;

namespace Shared.EventSourcing.Persistance.Repositories.Interfaces
{
    public interface IDomainEventRepository : IMongoRepository<DomainEventModel>
    {
        Task<IReadOnlyList<DomainEventModel>> GetPendingAsync(int batchSize, IReadOnlyCollection<string> excludedAggregates, CancellationToken cancellationToken);
        Task MarkAsPublishedAsync(ObjectId id, CancellationToken cancellationToken);
        Task EnsureIndexesAsync(CancellationToken cancellationToken);
    }
}
