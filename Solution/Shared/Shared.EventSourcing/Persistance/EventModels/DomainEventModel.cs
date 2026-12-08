using Shared.EventSourcing.Bson;
using Shared.EventSourcing.Communications.Events;
using Shared.EventSourcing.Persistance.Repositories;
using MongoDB.Bson.Serialization.Attributes;

namespace Shared.EventSourcing.Persistance
{
    [BsonCollection("eventStores")]
    public class DomainEventModel : Document
    {
        [BsonElement("timestamp")]
        public DateTime TimeStamp { get; set; }

        [BsonElement("aggregateIdentifier")]
        public required string AggregateIdentifier { get; set; }

        //[BsonElement("aggregateType")]
        //public string AggregateType { get; set; } = string.Empty;

        [BsonElement("version")]
        public int Version { get; set; }

        [BsonElement("eventType")]
        public string EventType { get; set; } = string.Empty;

        [BsonElement("eventData")]

        public DomainEvent EventData { get; set; }
    }
}
