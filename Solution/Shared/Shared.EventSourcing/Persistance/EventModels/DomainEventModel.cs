using Shared.EventSourcing.Bson;
using Shared.EventSourcing.Communications.Events;
using Shared.EventSourcing.Persistance.Repositories;
using MongoDB.Bson.Serialization.Attributes;

namespace Shared.EventSourcing.Persistance
{
    [BsonCollection("domainEvents")]
    public class DomainEventModel : Document
    {
        [BsonElement("timestamp")]
        public DateTime TimeStamp { get; set; }

        [BsonElement("aggregateIdentifier")]
        public required string AggregateIdentifier { get; set; }

        //[BsonElement("aggregateType")]
        //public string AggregateType { get; set; } = string.Empty;

        [BsonElement("aggregateVersion")]
        public int AggregateVersion { get; set; }

        [BsonElement("eventType")]
        public string EventType { get; set; } = string.Empty;

        /// <summary>Null until DomainEventRelay publishes it. Never create a TTL index on it: it would delete the history</summary>
        [BsonElement("publishedAt")]
        public DateTime? PublishedAt { get; set; }

        [BsonElement("eventData")]

        public DomainEvent EventData { get; set; }
    }
}
