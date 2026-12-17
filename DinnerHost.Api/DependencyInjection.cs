using DinnerHost.Application;
using DinnerHost.Infrastructure;

namespace DinnerHost.Api;

public static class DepedencyInjection
{

    public static IServiceCollection Dependencies(this IServiceCollection services, IConfiguration configuration)
    {
        services.ApplicationDependencies().InfrastructureDependencies(configuration);

        return services;
    }

}