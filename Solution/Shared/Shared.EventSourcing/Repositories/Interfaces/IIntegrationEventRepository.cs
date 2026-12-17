using MongoDB.Bson;
using Shared.EventSourcing.Persistance;
using Shared.EventSourcing.Persistance.Repositories.Interfaces;

namespace Services.Onboarding.Command.Infrastructure.Repositories.Interfaces
{
    public interface IIntegrationEventRepository : IMongoRepository<IntegrationEventModel>
    {
        Task<IReadOnlyList<IntegrationEventModel>> GetPendingAsync(int batchSize, CancellationToken cancellationToken);
        Task MarkAsPublishedAsync(ObjectId id, CancellationToken cancellationToken);
        Task RegisterFailedAttemptAsync(ObjectId id, string error, bool isFinalAttempt, CancellationToken cancellationToken);
        Task EnsureIndexesAsync(CancellationToken cancellationToken);
    }
}
