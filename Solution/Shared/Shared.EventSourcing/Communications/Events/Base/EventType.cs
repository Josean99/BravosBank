using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.EventSourcing.Communications.Events.Base
{
    public enum EventType
    {
        DomainEvent,
        IntegrationEvent
    }
}
