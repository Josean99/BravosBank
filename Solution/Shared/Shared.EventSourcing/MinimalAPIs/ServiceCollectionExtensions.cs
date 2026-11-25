using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Shared.EventSourcing.MinimalAPIs
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Register all the minimal APIs implementing IMinimalApi interface.
        /// </summary>
        public static IServiceCollection RegisterMinimalApis(this IServiceCollection services, Assembly assembly)
        {
            var minimalApis = assembly.GetTypes().Where
                (a=> typeof(IMinimalApi).IsAssignableFrom(a) && 
                a != typeof(IMinimalApi) && 
                a.IsPublic && 
                !a.IsAbstract);

            foreach (var api in minimalApis)
            {
                services.AddSingleton(typeof(IMinimalApi), api);
            }

            return services;
        }
    }
}
