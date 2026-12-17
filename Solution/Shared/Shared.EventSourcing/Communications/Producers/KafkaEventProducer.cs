using Confluent.Kafka;
using EventSourcing.Common.Communications.Producers.Interfaces;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Shared.EventSourcing.Communications.Events;
using Shared.EventSourcing.Communications.Events.Base;
using Shared.EventSourcing.Settings;

namespace HR.Command.Infrastructure.Persistance
{
    /// <summary>
    /// Keeps a single Kafka connection open. It is thread safe and must be registered as Singleton
    /// </summary>
    public sealed class KafkaEventProducer : IEventProducer, IDisposable
    {
        private readonly IProducer<string, string> _producer;

        public KafkaEventProducer(IOptions<KafkaSettings> kafkaSettings)
        {
            var config = new ProducerConfig
            {
                BootstrapServers = $"{kafkaSettings.Value.Hostname}:{kafkaSettings.Value.Port}",
                Acks = Acks.All
            };

            _producer = new ProducerBuilder<string, string>(config)
                                .SetKeySerializer(Serializers.Utf8)
                                .SetValueSerializer(Serializers.Utf8)
                                .Build();
        }

        // Same key => same partition => events of the same aggregate keep their order
        public Task ProduceDomainEventAsync(string topic, string key, DomainEvent @event)
        {
            return ProduceAsync(topic, key, @event);
        }

        public Task ProduceIntegrationEventAsync(string topic, string key, IntegrationEvent @event)
        {
            return ProduceAsync(topic, key, @event);
        }

        private async Task ProduceAsync(string topic, string key, BaseEvent @event)
        {
            var eventMessage = new Message<string, string>
            {
                Key = key,
                Value = JsonConvert.SerializeObject(@event)
            };

            var deliveryStatus = await _producer.ProduceAsync(topic, eventMessage);

            if (deliveryStatus.Status == PersistenceStatus.NotPersisted)
            {
                throw new Exception($"Failed to produce event {@event.GetType().Name} to topic {topic}. Status: {deliveryStatus.Status}");
            }
        }

        public void Dispose()
        {
            _producer.Flush(TimeSpan.FromSeconds(10));
            _producer.Dispose();
        }
    }
}
