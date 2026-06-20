using LogiTrack.Core.Interfaces;
using LogiTrack.Core.Requests;
using Microsoft.AspNetCore.Mvc;

namespace LogiTrack.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService) => _authService = authService;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var (success, errors) = await _authService.RegisterAsync(request);
        return success ? Ok(new { message = "User registered successfully." }) : BadRequest(new { errors });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var token = await _authService.LoginAsync(request);
        return token is null
            ? Unauthorized(new { message = "Invalid credentials." })
            : Ok(new { token, expiresIn = 3600 });
    }
}
