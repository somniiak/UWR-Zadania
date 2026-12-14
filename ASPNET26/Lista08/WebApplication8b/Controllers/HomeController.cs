using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication8b.Controllers;


[Authorize]
public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}