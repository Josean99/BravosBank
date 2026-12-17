using MediatR;

namespace Shared.EventSourcing.CQRS
{
    /// <summary>
    /// Marker for requests that change state. They are executed inside a transaction by TransactionBehavior
    /// </summary>
    public interface ICommand<TResponse> : IRequest<TResponse>
    {
    }
}
