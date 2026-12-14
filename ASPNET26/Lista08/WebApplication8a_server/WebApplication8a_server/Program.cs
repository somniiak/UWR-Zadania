using Microsoft.EntityFrameworkCore;
using WebApplication8a_server.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider
        .GetRequiredService<AppDbContext>()
        .Database.EnsureCreated();
}

app.MapGet("/people", async (AppDbContext db) =>
{
    var people = await db.People.ToListAsync();
    return Results.Ok(people);
});

app.MapPost("/people", async (People people, AppDbContext db) =>
{
    db.People.Add(people);
    await db.SaveChangesAsync();

    return Results.Ok(people);
});

app.Run();
