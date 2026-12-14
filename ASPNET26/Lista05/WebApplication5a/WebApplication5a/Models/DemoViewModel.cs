using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication5a.Models;

public class DemoViewModel
{
    [Required(ErrorMessage = "Podaj imię")]
    [Display(Name = "Imię")] 
    public string Imie { get; set; } = "";

    [DataType(DataType.Password)]
    [Display(Name = "Hasło")]
    public string Haslo { get; set; } = "";

    public string Opis { get; set; } = "";
    
    [Display(Name = "Ciastka")]
    public bool Ciastka { get; set; }
    public string Plec { get; set; } = "K";

    [Display(Name = "Kolor")]
    public int KolorId { get; set; }

    public List<SelectListItem> Kolory { get; set; } = new();
}