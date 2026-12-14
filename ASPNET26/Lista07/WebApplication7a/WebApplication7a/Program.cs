using Microsoft.AspNetCore.Authentication.Negotiate;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddAuthentication(NegotiateDefaults.AuthenticationScheme)
    .AddNegotiate();

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => "Hello World!");


app.MapGet("/zadanie1", (HttpContext context) => {
    var user = context.User;

    return Results.Ok(new
    {
        Name = user.Identity?.Name,
        AuthenticationType = user.Identity?.AuthenticationType
    });
}).RequireAuthorization();

// {
//   "name": "DESKTOP-RJIR8B8\\anon",
//   "authenticationType":"NTLM"
// }

// Autentykacją w trybie podstawowym
// (przeglądarka pyta o login i hasło)
// - przeglądarka wysyła żądanie do serwera
// - serwer odpowiada statusem 401 Unauthorized i nagłówkiem WWW-Authenticate: Basic
// - przeglądarka wyświetla okno logowania
// - kodowanie loginu i hasłoa w Base64 i przesyłanie w nagłówku Authorization.
// - serwer weryfikuje dane i rozpoznaje użytkownika.

// Uwierzytelniania w trybie zintegrowanym
// (użytkownik systemu/domeny rozpoznawany automatycznie)
// - przeglądarka wysyła żądanie do serwera
// - serwer odpowiada statusem 401 Unauthorized i nagłówkiem WWW-Authenticate: Negotiate
// - przeglądarka podejmuje negocjację tożsamości (wykorzystuje poświadczenia systemowe lub domenowe)
// - serwer weryfikuje otrzymane dane i rozpoznaje użytkownika
// - użytkownik nie musi podawać loginu ani hasła


//

app.Run();