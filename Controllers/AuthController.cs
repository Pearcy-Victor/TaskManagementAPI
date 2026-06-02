using Microsoft.AspNetCore.Mvc;
using TaskManagementAPI.DTOs.Auth;
using TaskManagementAPI.Services;

namespace TaskManagementAPI.Controllers;

// Purpose:     The HTTP surface for /api/auth/*.
// Why it exists: Controllers are the thinnest layer in the app — they just
//               translate HTTP into service calls and service results into
//               status codes. They DO NOT hash passwords, query the DB, or
//               sign JWTs. That's all in AuthService.
// Pipeline role: Mapped to the request pipeline by app.MapControllers() in
//                Program.cs. [ApiController] gives us free 400 responses
//                for DataAnnotation failures on the request DTO.
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Register a new user and return a JWT.
    /// </summary>
    /// <remarks>
    /// Request body: RegisterRequest (Username, Email, Password).
    /// Response 200: AuthResponse (Token, UserId, Username, Role).
    /// Response 400: validation failure (DataAnnotation on RegisterRequest) OR
    ///               the username/email is already taken.
    /// </remarks>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        // Service returns null when the username/email is already in use.
        // We turn that into a clean 400 with a helpful message instead of
        // letting a unique-index violation bubble up as a 500.
        var result = await _authService.RegisterAsync(request);
        if (result is null)
            return BadRequest(new { message = "Username or email is already taken." });

        return Ok(result);
    }

    /// <summary>
    /// Exchange username + password for a JWT.
    /// </summary>
    /// <remarks>
    /// Request body: LoginRequest (Username, Password).
    /// Response 200: AuthResponse (Token, UserId, Username, Role).
    /// Response 400: missing username/password.
    /// Response 401: invalid credentials.
    /// </remarks>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        if (result is null)
            return Unauthorized(new { message = "Invalid username or password." });

        return Ok(result);
    }
}
