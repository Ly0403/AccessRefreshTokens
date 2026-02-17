using AccessRefreshTokens.Database;
using AccessRefreshTokens.Middlewares;
using AccessRefreshTokens.Options;
using Carter;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace AccessRefreshTokens.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection AddServiceExtensions(this IServiceCollection services)
    {
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddDbContext<AppDbContext>();
        services.AddCarter();
        services.AddProblemDetails();

        services.AddOptions<JwtOptions>().ValidateOnStart().ValidateDataAnnotations();
        services.ConfigureOptions<JwtOptionsSetup>();
        services.ConfigureOptions<JwtBearerOptionsSetup>();

        services.AddAuthorization();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        return services;
    }
}
