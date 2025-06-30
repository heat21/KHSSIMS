using Microsoft.Extensions.DependencyInjection;

namespace DAV.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            var assembly = typeof(DependencyInjection).Assembly;


            return services;
        }
    }
}
