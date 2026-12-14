using Microsoft.AspNetCore.Mvc;
using WebApplication5b.Data;
using WebApplication5b.Models;

namespace WebApplication5b.Controllers;

[Route("student")]
public class StudentController : Controller
{
    private readonly AppDbContext db;

    public StudentController(AppDbContext db) => this.db = db;

    [HttpGet("")]
    public IActionResult Index()
    {
        return View(db.Students.ToList());
    }

    [HttpGet("dodawanie")]
    public IActionResult Create() => View();

    [HttpPost("dodawanie")]
    public IActionResult Create(Student s)
    {
        if (!ModelState.IsValid)
            return View(s);
        
        db.Students.Add(s);
        db.SaveChanges();
        return RedirectToAction("Index");
    }

    [HttpGet("edycja/{id}")]
    public IActionResult Edit(int id = 0)
    {
        var s = db.Students.Find(id);
        
        if (s == null)
            return NotFound();
        
        return View(s);
    }

    [HttpPost("edycja/{id}")]
    public IActionResult Edit(int id, Student s)
    {
        if (!ModelState.IsValid)
            return View(s);
        
        db.Students.Update(s);
        db.SaveChanges();
        
        return RedirectToAction("Index");
    }

    [HttpGet("usuwanie/{id}")]
    public IActionResult Delete(int id = 0)
    {
        var s = db.Students.Find(id);
        
        if (s == null)
            return NotFound();
        
        return View(s);
    }

    [HttpPost("usuwanie/{id}")]
    public IActionResult DeleteConfirmed(int id)
    {
        var s = db.Students.Find(id);
        
        if (s != null)
        {
            db.Students.Remove(s);
            db.SaveChanges();
        }
        
        return RedirectToAction("Index");
    }
}
