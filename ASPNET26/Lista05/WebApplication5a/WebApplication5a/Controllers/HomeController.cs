using Microsoft.AspNetCore.Mvc;
using WebApplication5a.Models;

namespace WebApplication5a.Controllers;

public class HomeController : Controller
{
    [HttpGet]
    public IActionResult Index() =>
        View(new HomeModel());
}