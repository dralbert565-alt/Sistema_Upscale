using Prueba_Upscale.Models.DTOs;

namespace Prueba_Upscale.Services.Interfaces;

public interface IAuthService
{
    Task<AppResponse> LoginAsync(LoginDto dto, string ipAddress);
    Task<bool> IsAccountLockedAsync(string documentNumber);
    Task LogoutAsync();
}