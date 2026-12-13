using DinnerHost.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DinnerHost.Application;

public static class DependencyInjection
{
    public static IServiceCollection ApplicationDependencies(this IServiceCollection services)
    {
        services.AddScoped<IAuthenticationService, AuthenticationService>();

        return services;
    }
}