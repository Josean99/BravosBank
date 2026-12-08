namespace Shared.EventSourcing.Settings
{
    public class KafkaSettings
    {
        public string Hostname { get; set; } = string.Empty;
        public string Port { get; set; } = string.Empty;
    }

    public class KafkaTopicSettings
    {
        public string OnboardingCreatedEvent { get; set; } = string.Empty;
    }
}
