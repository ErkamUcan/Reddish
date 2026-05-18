using Microsoft.AspNetCore.Mvc;
using Reddish.Application.DTOs.Quotes;
using Reddish.Application.Services;

namespace Reddish.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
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
    [ProducesResponseType(typeof(QuoteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetRandom()
    {
        var result = await _quoteService.GetRandomAsync();

        return Ok(result);
    }
}