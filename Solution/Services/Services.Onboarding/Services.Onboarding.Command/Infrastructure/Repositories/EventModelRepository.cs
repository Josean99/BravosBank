using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Services.Onboarding.Command.Infrastructure.Repositories.Interfaces;
using Shared.EventSourcing.Persistance;
using Shared.EventSourcing.Persistance.Repositories;
using Shared.EventSourcing.Persistance.Repositories.Interfaces;
using Shared.EventSourcing.Settings;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Onboarding.Command.Infrastructure.Repositories
{
    public class EventModelRepository : MongoRepository<DomainEventModel>, IEventModelRepository
    {
        public EventModelRepository(IMongoClient mongoClient, IOptions<MongoSettings> options, IUnitOfWork unitOfWork) : base(mongoClient, options, unitOfWork)
        {
        }

        public async Task EnsureIndexesAsync(CancellationToken cancellationToken)
        {
            // Two concurrent writers can never store the same version of an aggregate
            var aggregateVersion = new CreateIndexModel<DomainEventModel>(
                Builders<DomainEventModel>.IndexKeys
                    .Ascending(x => x.AggregateIdentifier)
                    .Ascending(x => x.Version),
                new CreateIndexOptions { Name = "ux_aggregate_version", Unique = true });

            await _collection.Indexes.CreateOneAsync(aggregateVersion, cancellationToken: cancellationToken);
        }
    }
}
