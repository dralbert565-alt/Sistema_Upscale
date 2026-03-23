namespace Prueba_Upscale.Services.Interfaces;

public interface ISessionService
{
    void SetLastActivity();
    bool IsSessionExpired();
    int GetRemainingMinutes();
}