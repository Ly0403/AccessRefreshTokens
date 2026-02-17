using Carter;

namespace AccessRefreshTokens.Extensions;

public static class AppExtensions
{
    public static WebApplication MapAppExtensions(this WebApplication app)
    {
        app.UseExceptionHandler();
        app.MapCarter();
        return app;
    }
}
