using Microsoft.EntityFrameworkCore;
using WebApplication8b.Models;

namespace WebApplication8b.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
        
    public DbSet<Person> People { get; set; }
}