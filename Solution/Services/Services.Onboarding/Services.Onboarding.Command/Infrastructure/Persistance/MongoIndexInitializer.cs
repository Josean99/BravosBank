using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Services.Onboarding.Command.Infrastructure.Repositories.Interfaces;

namespace Services.Onboarding.Command.Infrastructure.Persistance
{
    public sealed class MongoIndexInitializer(IServiceScopeFactory scopeFactory) : IHostedService
    {
        private readonly IServiceScopeFactory _scopeFactory = scopeFactory;

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<IEventModelRepository>().EnsureIndexesAsync(cancellationToken);
            await scope.ServiceProvider.GetRequiredService<IIntegrationEventRepository>().EnsureIndexesAsync(cancellationToken);
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
