using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Services.Onboarding.Command.Infrastructure.Repositories.Interfaces;
using Shared.EventSourcing.Persistance;
using Shared.EventSourcing.Persistance.Repositories;
using Shared.EventSourcing.Persistance.Repositories.Interfaces;
using Shared.EventSourcing.Settings;

namespace Services.Onboarding.Command.Infrastructure.Repositories
{
    public class IntegrationEventRepository : MongoRepository<IntegrationEventModel>, IIntegrationEventRepository
    {
        private readonly OutboxSettings _outboxSettings;

        public IntegrationEventRepository(IMongoClient mongoClient, IOptions<MongoSettings> options, IUnitOfWork unitOfWork, IOptions<OutboxSettings> outboxSettings) : base(mongoClient, options, unitOfWork)
        {
            _outboxSettings = outboxSettings.Value;
        }

        public async Task<IReadOnlyList<IntegrationEventModel>> GetPendingAsync(int batchSize, CancellationToken cancellationToken)
        {
            return await _collection
                .Find(x => x.Status == OutboxStatus.Pending)
                .SortBy(x => x.TimeStamp)
                .ThenBy(x => x.Id)
                .Limit(batchSize)
                .ToListAsync(cancellationToken);
        }

        public async Task MarkAsPublishedAsync(ObjectId id, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            var update = Builders<IntegrationEventModel>.Update
                .Set(x => x.Status, OutboxStatus.Published)
                .Set(x => x.ProcessedAt, now)
                .Set(x => x.LastAttemptAt, now);

            await _collection.UpdateOneAsync(x => x.Id == id, update, cancellationToken: cancellationToken);
        }

        public async Task RegisterFailedAttemptAsync(ObjectId id, string error, bool isFinalAttempt, CancellationToken cancellationToken)
        {
            var update = Builders<IntegrationEventModel>.Update
                .Inc(x => x.Attempts, 1)
                .Set(x => x.LastError, error)
                .Set(x => x.LastAttemptAt, DateTime.UtcNow);

            if (isFinalAttempt)
            {
                update = update.Set(x => x.Status, OutboxStatus.Failed);
            }

            await _collection.UpdateOneAsync(x => x.Id == id, update, cancellationToken: cancellationToken);
        }

        public async Task EnsureIndexesAsync(CancellationToken cancellationToken)
        {
            var indexes = new[]
            {
                // Same message can't be stored twice
                new CreateIndexModel<IntegrationEventModel>(
                    Builders<IntegrationEventModel>.IndexKeys.Ascending(x => x.EventId),
                    new CreateIndexOptions { Name = "ux_event_id", Unique = true }),

                // Used by the relay to read pending messages in order
                new CreateIndexModel<IntegrationEventModel>(
                    Builders<IntegrationEventModel>.IndexKeys
                        .Ascending(x => x.Status)
                        .Ascending(x => x.TimeStamp),
                    new CreateIndexOptions { Name = "ix_status_timestamp" }),

                // Published messages are removed after the retention period (documents without processedAt never expire)
                new CreateIndexModel<IntegrationEventModel>(
                    Builders<IntegrationEventModel>.IndexKeys.Ascending(x => x.ProcessedAt),
                    new CreateIndexOptions { Name = "ttl_processed_at", ExpireAfter = _outboxSettings.PublishedRetention })
            };

            await _collection.Indexes.CreateManyAsync(indexes, cancellationToken);
        }
    }
}
