namespace Prueba_Upscale.Utils;

public static class Constants
{
    public const int MaxLoginAttempts = 5;
    public const int LockoutMinutes = 15;
    public const int SessionTimeoutMinutes = 20;
    public const int SessionWarningMinutes = 1;

    public static class SessionKeys
    {
        public const string UserId = "UserId";
        public const string UserName = "UserName";
        public const string LastActivity = "LastActivity";
    }

    public static class Messages
    {
        public const string InvalidUser = "El usuario ingresado no existe.";
        public const string InvalidPassword = "La contraseña es incorrecta.";
        public const string AccountLocked = "Tu cuenta ha sido bloqueada temporalmente. Intenta nuevamente más tarde.";
        public const string SessionExpired = "Tu sesión ha expirado. Por favor, inicia sesión nuevamente.";
        public const string SessionWarning = "Tu sesión está a punto de expirar.";
    }
}