using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Shared.EventSourcing.Persistance.Repositories.Interfaces;
using Shared.EventSourcing.Settings;

namespace Shared.EventSourcing.Persistance.Repositories
{
    public class DomainEventRepository : MongoRepository<DomainEventModel>, IDomainEventRepository
    {
        public DomainEventRepository(IMongoClient mongoClient, IOptions<MongoSettings> options, IUnitOfWork unitOfWork) : base(mongoClient, options, unitOfWork)
        {
        }

        public async Task<IReadOnlyList<DomainEventModel>> GetPendingAsync(int batchSize, IReadOnlyCollection<string> excludedAggregates, CancellationToken cancellationToken)
        {
            var filter = Builders<DomainEventModel>.Filter.Eq(x => x.PublishedAt, null);
            if (excludedAggregates.Count > 0)
            {
                filter &= Builders<DomainEventModel>.Filter.Nin(x => x.AggregateIdentifier, excludedAggregates);
            }

            // Version goes first: a batch never contains an event without the previous ones of its aggregate
            return await _collection
                .Find(filter)
                .SortBy(x => x.AggregateVersion)
                .ThenBy(x => x.TimeStamp)
                .Limit(batchSize)
                .ToListAsync(cancellationToken);
        }

        public async Task MarkAsPublishedAsync(ObjectId id, CancellationToken cancellationToken)
        {
            var update = Builders<DomainEventModel>.Update.Set(x => x.PublishedAt, DateTime.UtcNow);

            await _collection.UpdateOneAsync(x => x.Id == id, update, cancellationToken: cancellationToken);
        }

        public async Task EnsureIndexesAsync(CancellationToken cancellationToken)
        {
            var indexes = new[]
            {
                // Two concurrent writers can never store the same version of an aggregate
                new CreateIndexModel<DomainEventModel>(
                    Builders<DomainEventModel>.IndexKeys
                        .Ascending(x => x.AggregateIdentifier)
                        .Ascending(x => x.AggregateVersion),
                    new CreateIndexOptions { Name = "ux_aggregate_version", Unique = true }),

                // Used by the relay to read pending events in order
                new CreateIndexModel<DomainEventModel>(
                    Builders<DomainEventModel>.IndexKeys
                        .Ascending(x => x.PublishedAt)
                        .Ascending(x => x.AggregateVersion)
                        .Ascending(x => x.TimeStamp),
                    new CreateIndexOptions { Name = "ix_published_version_timestamp" })
            };

            await _collection.Indexes.CreateManyAsync(indexes, cancellationToken);
        }
    }
}
