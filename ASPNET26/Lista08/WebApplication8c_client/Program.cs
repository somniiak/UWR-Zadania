using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using JwtRegisteredClaimNames = System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames;

var plainTextSecurityKey = "This is super very secret encryption key";
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(plainTextSecurityKey));
var signingCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256Signature);

var claimsIdentity = new ClaimsIdentity( new List<Claim>
{
    new Claim(JwtRegisteredClaimNames.Name, "username1")
});

var securityTokenDescriptor = new SecurityTokenDescriptor
{
    Subject = claimsIdentity,
    SigningCredentials = signingCredentials,
};

var tokenHandler = new JwtSecurityTokenHandler();
var plainToken = tokenHandler.CreateToken(securityTokenDescriptor);
var signedAndEncodedToken = tokenHandler.WriteToken(plainToken);

Console.WriteLine(plainToken);
Console.WriteLine(signedAndEncodedToken);

HttpClient client =  new HttpClient();
client.DefaultRequestHeaders.Add("Authorization", "Bearer " + signedAndEncodedToken);

var res = await client.GetAsync("http://localhost:5025/api/Example");

if (res.StatusCode == System.Net.HttpStatusCode.OK)
{
    var result = await res.Content.ReadAsStringAsync();
    Console.WriteLine(result);
}
else
    Console.WriteLine("Status: " + res.StatusCode);
    
Console.ReadLine();
