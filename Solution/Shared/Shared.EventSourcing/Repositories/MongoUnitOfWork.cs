using MongoDB.Driver;
using Shared.EventSourcing.Persistance.Repositories.Interfaces;

namespace Shared.EventSourcing.Persistance.Repositories
{
    public sealed class MongoUnitOfWork(IMongoClient mongoClient) : IUnitOfWork
    {
        private readonly IMongoClient _mongoClient = mongoClient;
        private IClientSessionHandle? _session;

        public IClientSessionHandle? Session => _session;
        public bool HasActiveTransaction => _session?.IsInTransaction == true;

        public async Task BeginAsync(CancellationToken cancellationToken)
        {
            if (HasActiveTransaction)
            {
                throw new InvalidOperationException("A transaction is already in progress");
            }

            _session = await _mongoClient.StartSessionAsync(cancellationToken: cancellationToken);
            _session.StartTransaction();
        }

        public async Task CommitAsync(CancellationToken cancellationToken)
        {
            if (!HasActiveTransaction)
            {
                throw new InvalidOperationException("There is no active transaction to commit");
            }

            try
            {
                await _session!.CommitTransactionAsync(cancellationToken);
            }
            finally
            {
                DisposeSession();
            }
        }

        public async Task RollbackAsync(CancellationToken cancellationToken)
        {
            if (!HasActiveTransaction)
            {
                DisposeSession();
                return;
            }

            try
            {
                await _session!.AbortTransactionAsync(cancellationToken);
            }
            finally
            {
                DisposeSession();
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (HasActiveTransaction)
            {
                await _session!.AbortTransactionAsync();
            }
            DisposeSession();
        }

        private void DisposeSession()
        {
            _session?.Dispose();
            _session = null;
        }
    }
}
