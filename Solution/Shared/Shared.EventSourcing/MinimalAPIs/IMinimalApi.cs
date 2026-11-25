using Microsoft.AspNetCore.Routing;

namespace Shared.EventSourcing.MinimalAPIs
{
    /// <summary>
    /// Interface that all minimal APIs should implement.
    /// </summary>
    public interface IMinimalApi
    {
        void AddEndpoint(IEndpointRouteBuilder endpointRouteBuilder);

    }
}
