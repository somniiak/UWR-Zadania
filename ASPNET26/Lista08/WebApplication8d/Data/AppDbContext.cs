using Microsoft.EntityFrameworkCore;
using WebApplication8d.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
    
    public DbSet<Person> People { get; set; }
}