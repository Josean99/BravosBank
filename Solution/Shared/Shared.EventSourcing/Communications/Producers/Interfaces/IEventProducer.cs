using Shared.EventSourcing.Communications.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventSourcing.Common.Communications.Producers.Interfaces
{
    public interface IEventProducer
    {
        Task ProduceDomainEventAsync(string topic, string key, DomainEvent @event);
        Task ProduceIntegrationEventAsync(string topic, string key, IntegrationEvent @event);
    }
}
