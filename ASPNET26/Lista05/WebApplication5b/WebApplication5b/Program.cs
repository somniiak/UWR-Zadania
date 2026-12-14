using Microsoft.EntityFrameworkCore;
using WebApplication5b.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();
app.UseRouting();
app.MapGet("/", () => Results.Redirect("/student"));
app.MapControllers();

// https://stackoverflow.com/a/78852662
app.Services.CreateScope()
    .ServiceProvider.GetRequiredService<AppDbContext>()
    .Database.EnsureCreated();

app.Run();