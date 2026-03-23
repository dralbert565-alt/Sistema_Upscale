using Prueba_Upscale.Models.DTOs;
using Prueba_Upscale.Models.Entities;

namespace Prueba_Upscale.Services.Interfaces;

public interface IIdentityService
{
    Task<AppResponse> RegisterAsync(RegisterDto dto, string baseUrl);
    Task<User?> GetUserByTokenAsync(string token);
    Task<bool> HasWelcomeBeenShownAsync(string userId);
    Task MarkWelcomeAsShownAsync(string userId);
}