namespace Shared.EventSourcing.Communications.Events
{
    /// <summary>
    /// Translates internal domain events into the public integration events (0..n) exposed to other services
    /// </summary>
    public interface IIntegrationEventMapper
    {
        IEnumerable<IntegrationEvent> Map(DomainEvent domainEvent);
    }
}
