using System.Linq.Expressions;

namespace Shared.EventSourcing.Persistance.Repositories.Interfaces
{
    public interface IMongoRepository<TDocument> where TDocument : IDocument
    {
        IQueryable<TDocument> AsQueryable();
        Task InsertOneAsync(TDocument document, CancellationToken cancellationToken);
        Task<IEnumerable<TDocument>> FilterByAsync(Expression<Func<TDocument,bool>> filterExpression, CancellationToken cancellationToken);
    }
}
