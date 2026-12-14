using Shared.EventSourcing.Communications.Events.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.EventSourcing.Communications.Events
{
    public abstract class IntegrationEvent : BaseEvent
    {
        protected IntegrationEvent(string name) : base(name)
        {
            // Unique per message so consumers can deduplicate (the outbox guarantees at-least-once delivery)
            Id = Guid.CreateVersion7().ToString();
        }
        public override EventType Type { get; set; } = EventType.IntegrationEvent;
    }
}
