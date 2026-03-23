using Prueba_Upscale.Services.Interfaces;
using Prueba_Upscale.Utils;

namespace Prueba_Upscale.Services.Implementations;

public class SessionService(IHttpContextAccessor httpContext) : ISessionService
{
    public void SetLastActivity()
    {
        httpContext.HttpContext!.Session
            .SetString(Constants.SessionKeys.LastActivity, DateTime.UtcNow.ToString("O"));
    }

    public bool IsSessionExpired()
    {
        var value = httpContext.HttpContext!.Session
            .GetString(Constants.SessionKeys.LastActivity);

        if (string.IsNullOrEmpty(value)) return true;

        if (!DateTime.TryParse(value as string, out var lastActivity))
            return true;

        lastActivity = lastActivity.ToUniversalTime();
        return DateTime.UtcNow.Subtract(lastActivity).TotalMinutes >= Constants.SessionTimeoutMinutes;
    }

    public int GetRemainingMinutes()
    {
        var value = httpContext.HttpContext!.Session
            .GetString(Constants.SessionKeys.LastActivity);

        if (value == null) return 0;

        var lastActivity = DateTime.Parse(value).ToUniversalTime();
        var elapsed = DateTime.UtcNow.Subtract(lastActivity).TotalMinutes;
        return Math.Max(0, (int)(Constants.SessionTimeoutMinutes - elapsed));
    }
}