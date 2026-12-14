using Microsoft.EntityFrameworkCore;
using WebApplication8d.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();
app.UseDefaultFiles();
app.UseStaticFiles();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider
        .GetRequiredService<AppDbContext>()
        .Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}

app.MapGet("/person", async (AppDbContext db) =>
    {
        var people = await db.People.ToListAsync();
        return Results.Ok(people);
    })
.WithSummary("Pobiera listę wszystkich osób");

app.MapPost("/person", async (Person person, AppDbContext db) =>
{
    db.People.Add(person);
    await db.SaveChangesAsync();
    
    return Results.Ok(person);
})
.WithSummary("Dodawanie nowej osoby");

app.Run();
