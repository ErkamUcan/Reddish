using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reddish.Application.Services;
using System.Security.Claims;
using Reddish.Application.DTOs.Dashboard;

namespace Reddish.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly DashboardService _dashboardService;

    public DashboardController(DashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("summary")]
    [EndpointSummary("Get dashboard summary")]
    [EndpointDescription("Returns dashboard analytics including focus statistics, recent sessions, category breakdown and goal progress.")]
    [ProducesResponseType(typeof(DashboardSummaryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Summary()
    {
        var userId = GetUserId();

        var result = await _dashboardService.GetSummaryAsync(userId);

        return Ok(result);
    }

    private Guid GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)
                    ?? throw new Exception("UserId not found");

        return Guid.Parse(claim.Value);
    }
}