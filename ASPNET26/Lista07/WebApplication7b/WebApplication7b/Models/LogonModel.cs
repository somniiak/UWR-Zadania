using System.ComponentModel.DataAnnotations;

namespace WebApplication7b.Models;

public class LogonModel
{
    [Required(ErrorMessage = "Podaj nazwę użytkownika")]
    public string UserName { get; set; } = "";

    [Required(ErrorMessage = "Podaj hasło")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";
}