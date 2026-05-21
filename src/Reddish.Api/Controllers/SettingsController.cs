using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reddish.Application.Common.Responses;
using Reddish.Application.DTOs.Settings;
using Reddish.Application.Services;
using System.Security.Claims;
using Asp.Versioning;
namespace Reddish.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class SettingsController : BaseApiController
{
    private readonly SettingsService _settingsService;

    public SettingsController(SettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    [HttpGet]
    [EndpointSummary("Get user settings")]
    [EndpointDescription("Returns productivity and application settings for the authenticated user.")]
    [ProducesResponseType(typeof(ApiResponse<SettingsResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Get()
    {
        var userId = UserId;

        var result = await _settingsService.GetAsync(userId);

        return Ok(ApiResponse<SettingsResponse>.Ok(
            result,
            "Settings retrieved successfully"
        ));
    }

    [HttpPut]
    [EndpointSummary("Update user settings")]
    [EndpointDescription("Updates productivity and application settings for the authenticated user.")]
    [ProducesResponseType(typeof(ApiResponse<SettingsResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Update(UpdateSettingsRequest request)
    {
        var userId = UserId;

        var result = await _settingsService.UpdateAsync(userId, request);

        return Ok(ApiResponse<SettingsResponse>.Ok(
            result,
            "Settings updated successfully"
        ));
    }

}