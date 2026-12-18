using DinnerHost.Application.Common.Interface.Authentication;
using DinnerHost.Application.Common.Interface.Persistance;
using DinnerHost.Application.Common.Interface.Services;
using DinnerHost.Infrastructure.Authentication;
using DinnerHost.Infrastructure.Persistance;
using DinnerHost.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DinnerHost.Infrastructure;

public static class DependencyInjection
{
    
    public static IServiceCollection InfrastructureDependencies(this IServiceCollection service, IConfiguration configuration)
    {

        service.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));

        service.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        service.AddSingleton<IDateTimeProvider, DateTimeProvider>();

        service.AddSingleton<IUserRepository, UserRepository>();

        return service;
    }

}