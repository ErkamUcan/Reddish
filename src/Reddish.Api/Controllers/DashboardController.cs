using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reddish.Application.Common.Responses;
using Reddish.Application.DTOs.Dashboard;
using Reddish.Application.Services;
using System.Security.Claims;

namespace Reddish.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : BaseApiController
{
    private readonly DashboardService _dashboardService;

    public DashboardController(DashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("summary")]
    [EndpointSummary("Get dashboard summary")]
    [EndpointDescription("Returns dashboard analytics including focus statistics, recent sessions, category breakdown and goal progress.")]
    [ProducesResponseType(typeof(ApiResponse<DashboardSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Summary()
    {
        var userId = UserId;

        var result = await _dashboardService.GetSummaryAsync(userId);

        return Ok(ApiResponse<DashboardSummaryResponse>.Ok(
            result,
            "Dashboard summary retrieved successfully"
        ));
    }

}