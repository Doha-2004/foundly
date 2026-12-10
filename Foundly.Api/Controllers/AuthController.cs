using Foundly.Api.DTOs.Auth;
using Foundly.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Foundly.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthUserResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken ct)
    {
        var result = await _auth.RegisterAsync(request, ct);
        return result.Status switch
        {
            AuthStatus.Success => StatusCode(StatusCodes.Status201Created, result.User),
            AuthStatus.EmailTaken => Problem("An account with this email already exists.",
                statusCode: StatusCodes.Status409Conflict, title: "Email already registered"),
            _ => Problem("Registration is currently unavailable.",
                statusCode: StatusCodes.Status500InternalServerError, title: "Registration failed")
        };
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthUserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status423Locked)]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var result = await _auth.LoginAsync(request, ip, ct);
        return result.Status switch
        {
            AuthStatus.Success => Ok(result.User),
            AuthStatus.AccountDisabled => Problem("This account is blocked. Please contact support.",
                statusCode: StatusCodes.Status403Forbidden, title: "Account blocked"),
            AuthStatus.LockedOut => Problem("Too many failed attempts. Try again in 15 minutes.",
                statusCode: StatusCodes.Status423Locked, title: "Account locked"),
            _ => Problem("Invalid email or password.",
                statusCode: StatusCodes.Status401Unauthorized, title: "Login failed")
        };
    }
}
