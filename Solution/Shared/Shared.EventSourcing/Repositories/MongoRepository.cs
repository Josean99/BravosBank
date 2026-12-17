using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System.Linq.Expressions;
using Shared.EventSourcing.Persistance.Repositories.Interfaces;
using Shared.EventSourcing.Settings;
using Shared.EventSourcing.Bson;

namespace Shared.EventSourcing.Persistance.Repositories
{
    public abstract class MongoRepository<TDocument> : IMongoRepository<TDocument> where TDocument : IDocument
    {      
        
        protected readonly IMongoCollection<TDocument> _collection;
        private readonly IUnitOfWork _unitOfWork;

        protected MongoRepository(IMongoClient mongoClient, IOptions<MongoSettings> options, IUnitOfWork unitOfWork)
        {
            _collection = mongoClient
                .GetDatabase(options.Value.DatabaseName)
                .GetCollection<TDocument>(GetCollectionName(typeof(TDocument)));
            _unitOfWork = unitOfWork;
        }

        private protected string GetCollectionName(Type documentType)
        {
            BsonCollectionAttribute? bsonCollectionAttribute = documentType.GetCustomAttributes(typeof(BsonCollectionAttribute), true).FirstOrDefault() as BsonCollectionAttribute;
            if (bsonCollectionAttribute is not null)
            {
                return bsonCollectionAttribute.CollectionName;
            }
            throw new InvalidOperationException($"BsonCollection attribute is not defined in {documentType.Name}");
        }
        public async Task InsertOneAsync(TDocument document, CancellationToken cancellationToken)
        {
            var session = _unitOfWork.Session;
            if (session is not null)
            {
                await _collection.InsertOneAsync(session, document, null, cancellationToken);
                return;
            }
            await _collection.InsertOneAsync(document, null, cancellationToken);
        }

        public IQueryable<TDocument> AsQueryable()
        {
            return _collection.AsQueryable<TDocument>();
        }

        public async Task<IEnumerable<TDocument>> FilterByAsync(Expression<Func<TDocument, bool>> filterExpression, CancellationToken cancellationToken)
        {
            var session = _unitOfWork.Session;
            var result = session is not null
                ? await _collection.FindAsync(session, filterExpression, null, cancellationToken)
                : await _collection.FindAsync(filterExpression, null, cancellationToken);

            var resultList = await result.ToListAsync(cancellationToken);
            return resultList.Any() ? resultList : Enumerable.Empty<TDocument>();
        }
    }
}
