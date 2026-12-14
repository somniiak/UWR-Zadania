namespace WebApplication5a.Models;

public record ZadanieLink(string Tytul, string Controller, string Action);

public class HomeModel
{
    public string Przedmiot { get; set; } = "ASP.NET";
    public string Tytul { get; set; } = "Lista 5";
    
    public List<ZadanieLink> Zadania { get; set; } = new()
    {
        new("Zadanie 1: Html", "Demo", "Html"),
        new("Zadanie 1: Tagi", "Demo", "Tag"),
    };
}