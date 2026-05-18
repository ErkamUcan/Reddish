using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reddish.Application.DTOs.Settings;
using Reddish.Application.Services;
using System.Security.Claims;


namespace Reddish.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SettingsController : ControllerBase
{
    private readonly SettingsService _settingsService;

    public SettingsController(SettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    [HttpGet]
    [EndpointSummary("Get user settings")]
    [EndpointDescription("Returns productivity and application settings for the authenticated user.")]
    [ProducesResponseType(typeof(SettingsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Get()
    {
        var userId = GetUserId();

        var result = await _settingsService.GetAsync(userId);

        return Ok(result);
    }

    [HttpPut]
    [EndpointSummary("Update user settings")]
    [EndpointDescription("Updates productivity and application settings for the authenticated user.")]
    [ProducesResponseType(typeof(SettingsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Update(UpdateSettingsRequest request)
    {
        var userId = GetUserId();

        var result = await _settingsService.UpdateAsync(userId, request);

        return Ok(result);
    }

    private Guid GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)
                    ?? throw new Exception("UserId not found");

        return Guid.Parse(claim.Value);
    }
}