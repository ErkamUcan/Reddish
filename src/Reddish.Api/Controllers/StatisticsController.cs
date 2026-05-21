using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reddish.Application.Common.Responses;
using Reddish.Application.DTOs.Statistics;
using Reddish.Application.Services;
using Asp.Versioning;

namespace Reddish.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class StatisticsController : BaseApiController
{
    private readonly StatisticsService _statisticsService;

    public StatisticsController(StatisticsService statisticsService)
    {
        _statisticsService = statisticsService;
    }

    [HttpGet("weekly")]
    [EndpointSummary("Get weekly statistics")]
    [EndpointDescription("Returns weekly study statistics for the authenticated user.")]
    [ProducesResponseType(typeof(ApiResponse<WeeklyStatisticsResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Weekly()
    {
        var result = await _statisticsService.GetWeeklyAsync(UserId);

        return Ok(ApiResponse<WeeklyStatisticsResponse>.Ok(
            result,
            "Weekly statistics retrieved successfully"
        ));
    }

    [HttpGet("monthly")]
    [EndpointSummary("Get monthly statistics")]
    [EndpointDescription("Returns monthly study statistics for the authenticated user.")]
    [ProducesResponseType(typeof(ApiResponse<MonthlyStatisticsResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Monthly()
    {
        var result = await _statisticsService.GetMonthlyAsync(UserId);

        return Ok(ApiResponse<MonthlyStatisticsResponse>.Ok(
            result,
            "Monthly statistics retrieved successfully"
        ));
    }

    [HttpGet("categories")]
    [EndpointSummary("Get category statistics")]
    [EndpointDescription("Returns study time breakdown grouped by category.")]
    [ProducesResponseType(typeof(ApiResponse<List<CategoryStatisticsResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Categories()
    {
        var result = await _statisticsService.GetCategoryBreakdownAsync(UserId);

        return Ok(ApiResponse<List<CategoryStatisticsResponse>>.Ok(
            result,
            "Category statistics retrieved successfully"
        ));
    }

    [HttpGet("heatmap")]
    [EndpointSummary("Get study heatmap")]
    [EndpointDescription("Returns daily study heatmap data for the authenticated user.")]
    [ProducesResponseType(typeof(ApiResponse<List<HeatmapDayResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Heatmap([FromQuery] int year = 2026)
    {
        var result = await _statisticsService.GetHeatmapAsync(UserId, year);

        return Ok(ApiResponse<List<HeatmapDayResponse>>.Ok(
            result,
            "Heatmap data retrieved successfully"
        ));
    }

}