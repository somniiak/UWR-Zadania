using Microsoft.EntityFrameworkCore;
using WebApplication8a_server.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
    
    public DbSet<People> People { get; set; }
}