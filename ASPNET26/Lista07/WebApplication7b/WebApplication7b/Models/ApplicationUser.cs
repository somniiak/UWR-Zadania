using Microsoft.AspNetCore.Identity;

namespace WebApplication7b.Models;

public class ApplicationUser : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
}