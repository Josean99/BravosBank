using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.EventSourcing.Consumers
{
    public interface IEventConsumer
    {
        Task ConsumeDomainEvents(List<string> topics, CancellationToken cancellationToken);
    }
}
