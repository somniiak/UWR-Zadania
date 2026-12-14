using Microsoft.EntityFrameworkCore;
using WebApplication5b.Models;

namespace WebApplication5b.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<Student> Students => Set<Student>();
}