using DinnerHost.Application;
using DinnerHost.Infrastructure;

namespace DinnerHost.Api;

public static class DepedencyInjection
{

    public static IServiceCollection Dependencies(this IServiceCollection services)
    {
        services.ApplicationDependencies().InfrastructureDependencies();

        return services;
    }

}