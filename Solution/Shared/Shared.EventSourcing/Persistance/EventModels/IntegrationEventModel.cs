using Shared.EventSourcing.Bson;
using Shared.EventSourcing.Communications.Events;
using Shared.EventSourcing.Persistance.Repositories;
using MongoDB.Bson.Serialization.Attributes;

namespace Shared.EventSourcing.Persistance
{
    [BsonCollection("integrationEvents")]
    public class IntegrationEventModel : Document
    {
        [BsonElement("timestamp")]
        public DateTime TimeStamp { get; set; }

        [BsonElement("aggregateIdentifier")]
        public required string AggregateIdentifier { get; set; }

        [BsonElement("processedAt")]
        public DateTime ProcessedAt { get; set; }

        [BsonElement("eventType")]
        public string EventType { get; set; } = string.Empty;

        [BsonElement("eventData")]
        public IntegrationEvent EventData { get; set; }
    }
}
