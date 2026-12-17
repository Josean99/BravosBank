namespace Shared.EventSourcing.Settings
{
    public class IntegrationEventRelaySettings
    {
        public TimeSpan PollingInterval { get; set; } = TimeSpan.FromSeconds(1);
        public int BatchSize { get; set; } = 100;
        public int MaxAttempts { get; set; } = 10;
        public TimeSpan PublishedRetention { get; set; } = TimeSpan.FromDays(7);
    }
}
