namespace Shared.EventSourcing.Persistance
{
    public enum OutboxStatus
    {
        Pending,
        Published,
        Failed
    }
}
