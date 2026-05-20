using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reddish.Application.Common.Responses;
using Reddish.Application.DTOs.Reports;
using Reddish.Application.Services;

namespace Reddish.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportsController : BaseApiController
{
    private readonly ReportsService _reportsService;

    public ReportsController(ReportsService reportsService)
    {
        _reportsService = reportsService;
    }

    [HttpGet("weekly")]
    [EndpointSummary("Get weekly report")]
    [EndpointDescription("Returns a weekly productivity report.")]
    [ProducesResponseType(typeof(ApiResponse<WeeklyReportResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Weekly()
    {
        var result = await _reportsService.GetWeeklyReportAsync(UserId);

        return Ok(ApiResponse<WeeklyReportResponse>.Ok(
            result,
            "Weekly report retrieved successfully"
        ));
    }
}