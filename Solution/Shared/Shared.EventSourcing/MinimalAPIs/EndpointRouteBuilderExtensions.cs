using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Shared.EventSourcing.MinimalAPIs
{
    /// <summary>
    /// Registers minimal API endpoints to the endpoint route builder.
    /// </summary>
    public static class EndpointRouteBuilderExtensions
    {
        public static IEndpointRouteBuilder MapMinimalApisEndpoints(this IEndpointRouteBuilder endpointRouteBuilder)
        {
            endpointRouteBuilder.ServiceProvider.GetServices<IMinimalApi>()
                .ToList()
                .ForEach(minimalApi => minimalApi.AddEndpoint(endpointRouteBuilder));
            return endpointRouteBuilder;
        }
    }
}
