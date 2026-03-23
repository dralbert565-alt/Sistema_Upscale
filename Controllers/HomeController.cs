using Microsoft.AspNetCore.Mvc;
using Prueba_Upscale.Utils;

namespace Prueba_Upscale.Controllers;

public class HomeController : Controller
{
    [HttpGet]
    public IActionResult Welcome()
    {
        var userName = HttpContext.Session.GetString(Constants.SessionKeys.UserName);

        if (string.IsNullOrEmpty(userName))
            return RedirectToAction("Login", "Account");

        ViewBag.UserName = userName;
        return View();
    }

    [HttpGet]
    public IActionResult Profile()
    {
        var userName = HttpContext.Session.GetString(Constants.SessionKeys.UserName);

        if (string.IsNullOrEmpty(userName))
            return RedirectToAction("Login", "Account");

        return View();
    }

    [HttpGet]
    public IActionResult Error() => View();
}