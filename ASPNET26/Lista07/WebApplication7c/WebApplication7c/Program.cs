using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApplication7c.Data;
using WebApplication7c.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<MyDbContext>(options => { 
    options.UseNpgsql(builder.Configuration
        .GetConnectionString("DefaultConnection"));
});

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => {
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 4;
    options.Password.RequiredUniqueChars = 0;
}).AddEntityFrameworkStores<MyDbContext>();

builder.Services.ConfigureApplicationCookie(options => {
    options.LoginPath = "/Account/Logon";
    options.AccessDeniedPath = "/Home/AccessDenied";
    options.SlidingExpiration = true;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<MyDbContext>();

    db.Database.EnsureCreated();

    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();
    
    foreach (var role in new[] { "User", "Admin" })
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
}

app.UseRouting();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// Zabezpieczanie endpointów

app.MapGet("/api/private", (HttpContext context) => {
    return Results.Ok(new 
    { 
        Message = "Witaj, " + context.User.Identity?.Name
    });
}).RequireAuthorization();

app.MapGet("/api/admin", (HttpContext context) => {
    return Results.Ok(new 
    { 
        Message = "Witaj, administratorze " + context.User.Identity?.Name
    });
}).RequireAuthorization(policy => policy.RequireRole("Admin"));

app.Run();