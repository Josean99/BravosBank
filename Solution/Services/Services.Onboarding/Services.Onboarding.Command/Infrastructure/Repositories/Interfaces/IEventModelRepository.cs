using Shared.EventSourcing.Persistance;
using Shared.EventSourcing.Persistance.Repositories.Interfaces;

namespace Services.Onboarding.Command.Infrastructure.Repositories.Interfaces
{
    public interface IEventModelRepository : IMongoRepository<DomainEventModel>
    {
        Task EnsureIndexesAsync(CancellationToken cancellationToken);
    }
}
