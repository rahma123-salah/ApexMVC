using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace Apex.Service.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApexServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Register shared library dependencies
   
            return services;
        }
    }
}