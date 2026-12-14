using System.ComponentModel.DataAnnotations;

namespace WebApplication5b.Models;

public class Student
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Podaj imię")]
    public string Name { get; set; } = "";
    
    [Required(ErrorMessage = "Podaj nazwisko")]
    public string Surname { get; set; } = "";
}