using Microsoft.Extensions.DependencyInjection;

namespace NovaWorkspace.App
{
    public static class EntryPoint
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            return services;
        }
    }
}
