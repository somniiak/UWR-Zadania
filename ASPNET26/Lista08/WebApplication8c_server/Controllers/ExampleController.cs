using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication8c_server.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class ExampleController : ControllerBase
{
    public ExampleController() {}

    [HttpGet]
    public IActionResult Get()
    {
        return this.Ok($"WebAPI Service. Authenticated as {this.User.Identity.Name}");
    }
}