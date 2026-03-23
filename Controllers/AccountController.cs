using Microsoft.AspNetCore.Mvc;
using Prueba_Upscale.Models.DTOs;
using Prueba_Upscale.Models.ViewModels;
using Prueba_Upscale.Services.Interfaces;
using Prueba_Upscale.Utils;

namespace Prueba_Upscale.Controllers;

public class AccountController(IAuthService authService, IIdentityService identityService) : Controller
{
    [HttpGet]
    public IActionResult Login(string? reason)
    {
        if (reason == "expired")
            ViewBag.Message = Constants.Messages.SessionExpired;

        return View(new LoginViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        Console.WriteLine("ESTOY ACA");

        if (!ModelState.IsValid)
            return View(new LoginViewModel());

        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var response = await authService.LoginAsync(dto, ip);

        if (!response.Success)
        {
            var isLocked = await authService.IsAccountLockedAsync(dto.DocumentNumber);
            if (isLocked)
                return RedirectToAction(nameof(Locked));

            ViewBag.ErrorMessage = response.Message;
            return View(new LoginViewModel { DocumentNumber = dto.DocumentNumber, DocumentType = dto.DocumentType });
        }

        Console.WriteLine($"######## ErrorMessage: {response.Message}");
        Console.WriteLine($"######## DocumentNumber: {dto.DocumentNumber}");
        Console.WriteLine($"########  DocumentType: {dto.DocumentType}");

        return RedirectToAction("Profile", "Home");
    }

    [HttpGet]
    public async Task<IActionResult> Welcome(string token)
    {
        var user = await identityService.GetUserByTokenAsync(token);
        if (user == null)
            return RedirectToAction(nameof(Login));

        if (user.WelcomeShown)
            return RedirectToAction(nameof(Login));

        await identityService.MarkWelcomeAsShownAsync(user.Id.ToString());

        ViewBag.UserName = user.FullName;
        return View();
    }

    [HttpGet]
    public IActionResult Locked() => View();

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await authService.LogoutAsync();
        return RedirectToAction(nameof(Login));
    }

    [HttpPost]
    public IActionResult ExtendSession()
    {
        HttpContext.Session.SetString(Constants.SessionKeys.LastActivity, DateTime.UtcNow.ToString("O"));
        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var response = await identityService.RegisterAsync(dto, baseUrl);
        return Ok(response);
    }
}
