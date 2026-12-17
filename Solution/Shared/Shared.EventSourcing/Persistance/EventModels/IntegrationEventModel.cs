using Shared.EventSourcing.Bson;
using Shared.EventSourcing.Communications.Events;
using Shared.EventSourcing.Persistance.Repositories;
using MongoDB.Bson;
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

        [BsonElement("aggregateVersion")]
        public int AggregateVersion { get; set; }

        [BsonElement("topic")]
        public required string Topic { get; set; }

        [BsonElement("status")]
        [BsonRepresentation(BsonType.String)]
        public OutboxStatus Status { get; set; } = OutboxStatus.Pending;

        [BsonElement("attempts")]
        public int Attempts { get; set; }

        [BsonElement("lastError")]
        public string? LastError { get; set; }

        [BsonElement("lastAttemptAt")]
        public DateTime? LastAttemptAt { get; set; }

        [BsonElement("publishedAt")]
        public DateTime? PublishedAt { get; set; }

        [BsonElement("eventType")]
        public string EventType { get; set; } = string.Empty;

        [BsonElement("eventData")]
        public IntegrationEvent EventData { get; set; }
    }
}
