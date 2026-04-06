using Microsoft.AspNetCore.Mvc;
using Fast800Helper.Core.Models;
using Fast800Helper.Infrastructure.ExternalServices;

namespace Fast800Helper.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthenticationController(
    IAuthenticationService authenticationService,
    ILogger<AuthenticationController> logger) : ControllerBase
{
    private readonly IAuthenticationService _authenticationService = authenticationService;
    private readonly ILogger<AuthenticationController> _logger = logger;

    /// <summary>
    /// Authenticate user with Fast 800 credentials
    /// </summary>
    [HttpPost("login")]
    public async Task<ActionResult<AuthenticationResponse>> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var response = await _authenticationService.AuthenticateAsync(request.Email, request.Password);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Login failed for email: {Email}", request.Email);
            return Unauthorized(new { message = "Authentication failed" });
        }
    }

    /// <summary>
    /// Refresh authentication token
    /// </summary>
    [HttpPost("refresh")]
    public async Task<ActionResult<AuthenticationResponse>> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        if (string.IsNullOrEmpty(request.RefreshToken))
            return BadRequest(new { message = "Refresh token is required" });

        try
        {
            var response = await _authenticationService.RefreshTokenAsync(request.RefreshToken);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Token refresh failed");
            return Unauthorized(new { message = "Token refresh failed" });
        }
    }

    /// <summary>
    /// Validate current token
    /// </summary>
    [HttpPost("validate")]
    public async Task<IActionResult> ValidateToken([FromBody] ValidateTokenRequest request)
    {
        if (string.IsNullOrEmpty(request.AccessToken))
            return BadRequest(new { message = "Access token is required" });

        try
        {
            var isValid = await _authenticationService.ValidateTokenAsync(request.AccessToken);
            return Ok(new { isValid });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Token validation failed");
            return StatusCode(500, new { message = "Validation failed" });
        }
    }

    /// <summary>
    /// Revoke authentication token
    /// </summary>
    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] LogoutRequest request)
    {
        if (string.IsNullOrEmpty(request.AccessToken))
            return BadRequest(new { message = "Access token is required" });

        try
        {
            await _authenticationService.RevokeTokenAsync(request.AccessToken);
            return Ok(new { message = "Logged out successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Logout failed");
            return StatusCode(500, new { message = "Logout failed" });
        }
    }
}

public class RefreshTokenRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}

public class ValidateTokenRequest
{
    public string AccessToken { get; set; } = string.Empty;
}

public class LogoutRequest
{
    public string AccessToken { get; set; } = string.Empty;
}
