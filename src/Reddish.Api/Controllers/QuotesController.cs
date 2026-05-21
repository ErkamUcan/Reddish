using Microsoft.AspNetCore.Mvc;
using Reddish.Application.Common.Responses;
using Reddish.Application.DTOs.Quotes;
using Reddish.Application.Services;
using Asp.Versioning;

namespace Reddish.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class QuotesController : ControllerBase
{
    private readonly QuoteService _quoteService;

    public QuotesController(QuoteService quoteService)
    {
        _quoteService = quoteService;
    }

    [HttpGet("random")]
    [EndpointSummary("Get random quote")]
    [EndpointDescription("Returns a random motivational quote for the user interface.")]
    [ProducesResponseType(typeof(ApiResponse<QuoteResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetRandom()
    {
        var result = await _quoteService.GetRandomAsync();

        return Ok(ApiResponse<QuoteResponse>.Ok(
            result,
            "Quote retrieved successfully"
        ));
    }
}