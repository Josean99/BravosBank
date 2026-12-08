using Shared.EventSourcing.Communications.Events.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.EventSourcing.Communications.Events
{
    public class DomainEvent : BaseEvent
    {
        public DomainEvent(string name) : base(name)
        {
        }

        public int Version { get; set; }
        public override EventType Type { get; set; } = EventType.DomainEvent;
    }
}
