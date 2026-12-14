using MongoDB.Driver;

namespace Shared.EventSourcing.Persistance.Repositories.Interfaces
{
    /// <summary>
    /// Owns the MongoDB session/transaction shared by all repositories within the same scope
    /// </summary>
    public interface IUnitOfWork : IAsyncDisposable
    {
        IClientSessionHandle? Session { get; }
        bool HasActiveTransaction { get; }
        Task BeginAsync(CancellationToken cancellationToken);
        Task CommitAsync(CancellationToken cancellationToken);
        Task RollbackAsync(CancellationToken cancellationToken);
    }
}
