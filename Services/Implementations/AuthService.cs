using Microsoft.EntityFrameworkCore;
using Prueba_Upscale.Data;
using Prueba_Upscale.Models.DTOs;
using Prueba_Upscale.Services.Interfaces;
using Prueba_Upscale.Utils;
namespace Prueba_Upscale.Services.Implementations;
using BC = BCrypt.Net.BCrypt;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _db;
    private readonly IHttpContextAccessor _httpContext;

    public AuthService(ApplicationDbContext db, IHttpContextAccessor httpContext)
    {
        _db = db;
        _httpContext = httpContext;
    }

    public async Task<AppResponse> LoginAsync(LoginDto dto, string ipAddress)
    {
        if (await IsAccountLockedAsync(dto.DocumentNumber))
            return AppResponse.Fail(Constants.Messages.AccountLocked);

        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.DocumentNumber == dto.DocumentNumber);

        if (user == null)
            return AppResponse.Fail(Constants.Messages.InvalidUser);

        if (!BC.Verify(dto.Password, user.PasswordHash))
        {
            user.AccessFailedCount++;
            if (user.AccessFailedCount >= Constants.MaxLoginAttempts)
                user.LockoutEnd = DateTime.UtcNow.AddMinutes(Constants.LockoutMinutes);

            await _db.SaveChangesAsync();
            return AppResponse.Fail(Constants.Messages.InvalidPassword);
        }

        user.AccessFailedCount = 0;
        user.LockoutEnd = null;
        await _db.SaveChangesAsync();

        var session = _httpContext.HttpContext!.Session;
        session.SetString(Constants.SessionKeys.UserId, user.Id.ToString());
        session.SetString(Constants.SessionKeys.UserName, user.FullName);
        session.SetString(Constants.SessionKeys.LastActivity, DateTime.UtcNow.ToString("O"));

        return AppResponse.Ok(data: new { user.FullName, user.Position });
    }

    public async Task<bool> IsAccountLockedAsync(string documentNumber)
    {
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.DocumentNumber == documentNumber);

        if (user?.LockoutEnd == null) return false;
        return user.LockoutEnd > DateTime.UtcNow;
    }

    public Task LogoutAsync()
    {
        _httpContext.HttpContext!.Session.Clear();
        return Task.CompletedTask;
    }
}