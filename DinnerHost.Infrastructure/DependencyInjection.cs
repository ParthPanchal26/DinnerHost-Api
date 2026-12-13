using Microsoft.Extensions.DependencyInjection;

namespace DinnerHost.Infrastructure;

public static class DependencyInjection
{
    
    public static IServiceCollection InfrastructureDependencies(this IServiceCollection service)
    {
        return service;
    }

}