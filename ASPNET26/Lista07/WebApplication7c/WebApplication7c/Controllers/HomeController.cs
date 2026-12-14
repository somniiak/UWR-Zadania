using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication7c.Controllers;

public class HomeController : Controller
{
    [AllowAnonymous]
    public IActionResult Index()
    {
        return View();
    }
    
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = 403;
        return View();
    }

    [Authorize(Roles = "User,Admin")]
    public IActionResult Private()
    {
        return View();
    }
    
    [Authorize(Roles = "Admin")]
    public IActionResult Admin()
    {
        return View();
    }
}