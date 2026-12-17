using MongoDB.Bson;

namespace Shared.EventSourcing.Persistance.Repositories.Interfaces
{
    public interface IIntegrationEventRepository : IMongoRepository<IntegrationEventModel>
    {
        Task<IReadOnlyList<IntegrationEventModel>> GetPendingAsync(int batchSize, IReadOnlyCollection<string> excludedAggregates, CancellationToken cancellationToken);
        Task<IReadOnlyList<string>> GetAggregatesWithFailedEventsAsync(CancellationToken cancellationToken);
        Task MarkAsPublishedAsync(ObjectId id, CancellationToken cancellationToken);
        Task RegisterFailedAttemptAsync(ObjectId id, string error, bool isFinalAttempt, CancellationToken cancellationToken);
        Task EnsureIndexesAsync(CancellationToken cancellationToken);
    }
}
