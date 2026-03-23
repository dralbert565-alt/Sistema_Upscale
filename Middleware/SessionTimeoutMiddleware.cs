using Prueba_Upscale.Services.Interfaces;
using Prueba_Upscale.Utils;

namespace Prueba_Upscale.Middleware;

public class SessionTimeoutMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ISessionService sessionService)
    {
        var path = context.Request.Path.Value?.ToLower();
        bool isPublicPath = path != null && (
            path.Contains("/account/login") ||
            path.Contains("/account/locked") ||
            path.Contains("/account/logout") ||
            path.Contains("/account/register") ||
            path.Contains("/account/welcome"));

        if (!isPublicPath && sessionService.IsSessionExpired())
        {
            context.Session.Clear();
            // solo manda reason=expired si habia sesion activa antes
            var hadSession = !string.IsNullOrEmpty(context.Session.GetString("UserId"));
            var redirect = hadSession ? "/Account/Login?reason=expired" : "/Account/Login";
            context.Response.Redirect(redirect);
            return;
        }

        if (!isPublicPath)
            sessionService.SetLastActivity();

        await next(context);
    }
}