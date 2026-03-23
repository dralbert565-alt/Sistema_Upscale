using Microsoft.EntityFrameworkCore;
using Prueba_Upscale.Data;
using Prueba_Upscale.Models.DTOs;
using Prueba_Upscale.Models.Entities;
using Prueba_Upscale.Services.Interfaces;
using BC = BCrypt.Net.BCrypt;

namespace Prueba_Upscale.Services.Implementations;

public class IdentityService(ApplicationDbContext db) : IIdentityService
{
    public async Task<AppResponse> RegisterAsync(RegisterDto dto, string baseUrl)
    {
        var exists = await db.Users.AnyAsync(u => u.DocumentNumber == dto.DocumentNumber);
        if (exists)
            return AppResponse.Fail("El documento ya está registrado.");

        var token = Guid.NewGuid().ToString("N");

        var user = new User
        {
            FullName = dto.FullName,
            DocumentNumber = dto.DocumentNumber,
            DocumentType = dto.DocumentType,
            Email = dto.Email,
            Position = dto.Position,
            PasswordHash = BC.HashPassword(dto.Password),
            ActivationToken = token,
            IsActive = true,
            WelcomeShown = false
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        var link = $"{baseUrl}/Account/Welcome?token={token}";

        return AppResponse.Ok(data: new { user.FullName, user.Email, WelcomeLink = link });
    }

    public async Task<User?> GetUserByTokenAsync(string token)
    {
        return await db.Users.FirstOrDefaultAsync(u => u.ActivationToken == token);
    }

    public async Task<bool> HasWelcomeBeenShownAsync(string userId)
    {
        var user = await db.Users.FindAsync(userId);
        return user?.WelcomeShown ?? true;
    }

    public async Task MarkWelcomeAsShownAsync(string userId)
    {
        var user = await db.Users.FindAsync(userId);
        if (user == null) return;
        user.WelcomeShown = true;
        await db.SaveChangesAsync();
    }
}