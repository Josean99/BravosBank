using Microsoft.Extensions.Options;
using Shared.EventSourcing.Communications.Events.Base;
using Shared.EventSourcing.Settings;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.EventSourcing.Persistance
{
    public class EventTopicFactory(IOptions<KafkaTopicSettings> kafkaSettings) : IEventTopicFactory
    {
        private readonly Dictionary<string, string> _topicMap = BuildTopicMap(kafkaSettings.Value);

        public string GetTopic(BaseEvent @event)
        {
            var eventType = @event.GetType().Name;

            if (_topicMap.TryGetValue(eventType, out var topic))
                return topic;

            throw new InvalidOperationException($"No topic registered for event type '{eventType}'");
        }

        private static Dictionary<string, string> BuildTopicMap(KafkaTopicSettings settings)
        {
            return typeof(KafkaTopicSettings)
                .GetProperties()
                .ToDictionary(
                    p => p.Name,
                    p => (string)(p.GetValue(settings) ?? throw new InvalidOperationException($"Topic '{p.Name}' is not configured"))
                );
        }
    }
}
