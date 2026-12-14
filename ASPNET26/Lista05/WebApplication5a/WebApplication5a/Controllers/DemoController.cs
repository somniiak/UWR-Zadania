using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication5a.Models;

namespace WebApplication5a.Controllers;

public class DemoController : Controller
{
    private static List<SelectListItem> Kolory() => new()
    {
        new ("Czerwony", "1"),
        new ("Żółty", "2"),
        new ("Zielony", "3"),
    };
    
    // HTML
    
    [HttpGet]
    public IActionResult Html() =>
        View(new DemoViewModel() { Kolory = Kolory() });

    [HttpPost]
    public IActionResult Html(DemoViewModel m)
    {
        m.Kolory = Kolory();
        
        if (!ModelState.IsValid)
            return View(m);
        
        return Content($"{m.Imie}, kolor {m.KolorId}, płeć: {m.Plec}, ciastka: {m.Ciastka}");
    }

    // Tag Helpers
    
    [HttpGet]
    public IActionResult Tag() =>
        View(new DemoViewModel { Kolory = Kolory() });

    [HttpPost]
    public IActionResult Tag(DemoViewModel m)
    {
        m.Kolory = Kolory();
        
        if (!ModelState.IsValid)
            return View(m);
        
        return Content($"{m.Imie}, kolor {m.KolorId}, płeć: {m.Plec}, ciastka: {m.Ciastka}");
    }
}