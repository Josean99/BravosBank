using Shared.EventSourcing.Communications.Events.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.EventSourcing.Persistance
{
    public interface IEventTopicFactory
    {
        string GetTopic(BaseEvent @event);
    }
}
