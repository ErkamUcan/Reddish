using Microsoft.AspNetCore.Mvc;
using Reddish.Application.DTOs.Auth;
using Reddish.Application.Interfaces;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using System.IdentityModel.Tokens.Jwt;

namespace Reddish.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        private readonly IUserRepository _userRepository;

        public AuthController(IAuthService authService, IUserRepository userRepository)
        {
            _authService = authService;
            _userRepository = userRepository;
        }

        [HttpPost("register")]
        [EndpointSummary("Register user")]
        [EndpointDescription("Creates a new user account and returns JWT access and refresh tokens.")]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var response = await _authService.RegisterAsync(request);
            return Ok(response);
        }

        [HttpPost("login")]
        [EndpointSummary("Login user")]
        [EndpointDescription("Authenticates the user and returns JWT access and refresh tokens.")]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var response = await _authService.LoginAsync(request);
            return Ok(response);
        }

        [HttpGet("me")]
        [Authorize]
        [EndpointSummary("Get current user")]
        [EndpointDescription("Returns information about the currently authenticated user.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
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

            return Ok(response);
        }

        [HttpPost("refresh")]
        [EndpointSummary("Refresh access token")]
        [EndpointDescription("Generates a new access token and refresh token using a valid refresh token.")]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Refresh(RefreshTokenRequest request)
        {
            var response = await _authService.RefreshAsync(request);

            return Ok(response);
        }

        [HttpPost("logout")]
        [EndpointSummary("Logout user")]
        [EndpointDescription("Revokes the provided refresh token and logs the user out.")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Logout(LogoutRequest request)
        {
            await _authService.LogoutAsync(request);

            return NoContent();
        }

    }
}