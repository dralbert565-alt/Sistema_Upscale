namespace Prueba_Upscale.Extensions;

public static class SessionExtensions
{
    public static bool IsAuthenticated(this ISession session)
    {
        return !string.IsNullOrEmpty(session.GetString("UserId"));
    }

    public static string GetUserName(this ISession session)
    {
        return session.GetString("UserName") ?? string.Empty;
    }

    public static string GetUserId(this ISession session)
    {
        return session.GetString("UserId") ?? string.Empty;
    }
}