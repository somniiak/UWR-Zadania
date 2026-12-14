using System.ComponentModel.DataAnnotations;

namespace WebApplication7b.Models;

public class RegisterModel
{
    [Required(ErrorMessage = "Podaj nazwę użytkownika")]
    public string UserName { get; set; } = "";

    [Required(ErrorMessage = "Podaj email")]
    [EmailAddress(ErrorMessage = "Nieprawidłowy email")]
    public string Email { get; set; } = "";

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    [Required(ErrorMessage = "Podaj hasło")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Required]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Hasła nie są identyczne")]
    public string ConfirmPassword { get; set; } = "";
}