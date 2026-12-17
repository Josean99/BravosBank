using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Shared.EventSourcing.Persistance.Repositories.Interfaces;
using Shared.EventSourcing.Settings;

namespace Shared.EventSourcing.Persistance.Repositories
{
    public class IntegrationEventRepository : MongoRepository<IntegrationEventModel>, IIntegrationEventRepository
    {
        private readonly IntegrationEventRelaySettings _relaySettings;

        public IntegrationEventRepository(IMongoClient mongoClient, IOptions<MongoSettings> options, IUnitOfWork unitOfWork, IOptions<IntegrationEventRelaySettings> relaySettings) : base(mongoClient, options, unitOfWork)
        {
            _relaySettings = relaySettings.Value;
        }

        public async Task<IReadOnlyList<IntegrationEventModel>> GetPendingAsync(int batchSize, IReadOnlyCollection<string> excludedAggregates, CancellationToken cancellationToken)
        {
            var filter = Builders<IntegrationEventModel>.Filter.Eq(x => x.Status, OutboxStatus.Pending);
            if (excludedAggregates.Count > 0)
            {
                filter &= Builders<IntegrationEventModel>.Filter.Nin(x => x.AggregateIdentifier, excludedAggregates);
            }

            // Version goes first: a batch never contains an event without the previous pending ones of its aggregate
            return await _collection
                .Find(filter)
                .SortBy(x => x.AggregateVersion)
                .ThenBy(x => x.TimeStamp)
                .ThenBy(x => x.Id)
                .Limit(batchSize)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<string>> GetAggregatesWithFailedEventsAsync(CancellationToken cancellationToken)
        {
            using var cursor = await _collection.DistinctAsync(x => x.AggregateIdentifier, x => x.Status == OutboxStatus.Failed, cancellationToken: cancellationToken);
            return await cursor.ToListAsync(cancellationToken);
        }

        public async Task MarkAsPublishedAsync(ObjectId id, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            var update = Builders<IntegrationEventModel>.Update
                .Set(x => x.Status, OutboxStatus.Published)
                .Set(x => x.PublishedAt, now)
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
                // Used by the relay to read pending messages in order
                new CreateIndexModel<IntegrationEventModel>(
                    Builders<IntegrationEventModel>.IndexKeys
                        .Ascending(x => x.Status)
                        .Ascending(x => x.AggregateVersion)
                        .Ascending(x => x.TimeStamp)
                        .Ascending(x => x.Id),
                    new CreateIndexOptions { Name = "ix_status_version_timestamp" }),

                // Published messages are removed after the retention period (documents without publishedAt never expire)
                new CreateIndexModel<IntegrationEventModel>(
                    Builders<IntegrationEventModel>.IndexKeys.Ascending(x => x.PublishedAt),
                    new CreateIndexOptions { Name = "ttl_published_at", ExpireAfter = _relaySettings.PublishedRetention })
            };

            await _collection.Indexes.CreateManyAsync(indexes, cancellationToken);
        }
    }
}
