using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Services.Onboarding.Command.Infrastructure.Repositories.Interfaces;
using Shared.EventSourcing.Persistance.Repositories;
using Shared.EventSourcing.Settings;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Onboarding.Command.Infrastructure.Repositories
{
    public class EventModelRepository : MongoRepository<EventModel>, IEventModelRepository
    {
        public EventModelRepository(IMongoClient mongoClient, IOptions<MongoSettings> options) : base(mongoClient, options)
        {
        }
    }
}
