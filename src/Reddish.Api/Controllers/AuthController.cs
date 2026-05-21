using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reddish.Application.Common.Responses;
using Reddish.Application.DTOs.Auth;
using Reddish.Application.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.RateLimiting;
using Asp.Versioning;

namespace Reddish.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IUserRepository _userRepository;

    public AuthController(
        IAuthService authService,
        IUserRepository userRepository)
    {
        _authService = authService;
        _userRepository = userRepository;
    }

    [HttpPost("register")]
    [EnableRateLimiting("AuthPolicy")]
    [EndpointSummary("Register user")]
    [EndpointDescription("Creates a new user account and returns JWT access and refresh tokens.")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var response = await _authService.RegisterAsync(request);

        return Ok(ApiResponse<AuthResponse>.Ok(
            response,
            "Registration successful"
        ));
    }

    [HttpPost("login")]
    [EnableRateLimiting("AuthPolicy")]
    [EndpointSummary("Login user")]
    [EndpointDescription("Authenticates the user and returns JWT access and refresh tokens.")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var response = await _authService.LoginAsync(request);

        return Ok(ApiResponse<AuthResponse>.Ok(
            response,
            "Login successful"
        ));
    }

    [HttpGet("me")]
    [Authorize]
    [EndpointSummary("Get current user")]
    [EndpointDescription("Returns information about the currently authenticated user.")]
    [ProducesResponseType(typeof(ApiResponse<CurrentUserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Me()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)
                          ?? User.FindFirst(JwtRegisteredClaimNames.Sub);

        if (userIdClaim == null)
            return Unauthorized();

        var userId = Guid.Parse(userIdClaim.Value);

        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null)
            return NotFound();

        var response = new CurrentUserResponse
        {
            Id = user.Id,
            Email = user.Email,
            FullName = user.FullName
        };

        return Ok(ApiResponse<CurrentUserResponse>.Ok(
            response,
            "Current user retrieved successfully"
        ));
    }

    [HttpPost("refresh")]
    [EnableRateLimiting("AuthPolicy")]
    [EndpointSummary("Refresh access token")]
    [EndpointDescription("Generates a new access token and refresh token using a valid refresh token.")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh(RefreshTokenRequest request)
    {
        var response = await _authService.RefreshAsync(request);

        return Ok(ApiResponse<AuthResponse>.Ok(
            response,
            "Token refreshed successfully"
        ));
    }

    [HttpPost("logout")]
    [EndpointSummary("Logout user")]
    [EndpointDescription("Revokes the provided refresh token and logs the user out.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Logout(LogoutRequest request)
    {
        await _authService.LogoutAsync(request);

        return NoContent();
    }
}