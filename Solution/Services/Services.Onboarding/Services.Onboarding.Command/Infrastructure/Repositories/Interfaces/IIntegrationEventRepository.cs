using Shared.EventSourcing.Persistance;
using Shared.EventSourcing.Persistance.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Onboarding.Command.Infrastructure.Repositories.Interfaces
{
    public interface IIntegrationEventRepository : IMongoRepository<IntegrationEventModel>
    {

    }
}
