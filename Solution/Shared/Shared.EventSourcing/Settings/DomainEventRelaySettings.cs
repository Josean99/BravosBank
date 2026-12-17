namespace Shared.EventSourcing.Settings
{
    public class DomainEventRelaySettings
    {
        /// <summary>Internal topic: only the Query side of the same service should consume it</summary>
        public string Topic { get; set; } = string.Empty;
        public TimeSpan PollingInterval { get; set; } = TimeSpan.FromSeconds(1);
        public int BatchSize { get; set; } = 100;
    }
}
