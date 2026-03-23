using Microsoft.Extensions.DependencyInjection;
using Prueba_Upscale.Services.Implementations;
using Prueba_Upscale.Services.Interfaces;

namespace Prueba_Upscale.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ISessionService, SessionService>();
        services.AddScoped<IIdentityService, IdentityService>();
        return services;
    }
}