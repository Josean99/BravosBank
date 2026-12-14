using MediatR;

namespace Services.Onboarding.Command.Features.Abstractions
{
    /// <summary>
    /// Marker for requests that change state. They are executed inside a transaction by TransactionBehavior
    /// </summary>
    public interface ICommand<TResponse> : IRequest<TResponse>
    {
    }
}
