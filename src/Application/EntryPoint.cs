using Microsoft.Extensions.DependencyInjection;

namespace NovaWorkspace.Application
{
    public static class EntryPoint
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            return services;
        }
    }
}
