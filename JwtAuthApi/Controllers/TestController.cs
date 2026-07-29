using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuthApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TestController : ControllerBase
{
    [Authorize(Roles = "Admin")]
    [HttpGet("secure")]
    public IActionResult SecureEndpoint()
    {
        return Ok("You have accessed a protected endpoint!");
    }

    [AllowAnonymous]
    [HttpGet("public")]
    public IActionResult PublicEndpoint()
    {
        return Ok("Anyone can access this endpoint.");
    }
}