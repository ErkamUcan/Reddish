using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reddish.Application.DTOs.StudySession;
using Reddish.Application.Services;
using System.Security.Claims;


namespace Reddish.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StudySessionController : ControllerBase
{
    private readonly StudySessionService _studySessionService;

    public StudySessionController(StudySessionService studySessionService)
    {
        _studySessionService = studySessionService;
    }

    [HttpPost]
    [EndpointSummary("Create study session")]
    [EndpointDescription("Creates a new study session for the authenticated user.")]
    [ProducesResponseType(typeof(StudySessionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create(CreateStudySessionRequest request)
    {
        var userId = GetUserId();
        var result = await _studySessionService.CreateAsync(userId, request);
        return Ok(result);
    }

    [HttpGet]
    [EndpointSummary("Get all study sessions")]
    [EndpointDescription(" paginated and filtered study sessions for the authenticated user.")]
    [ProducesResponseType(typeof(List<StudySessionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll(
    [FromQuery] StudySessionQueryRequest query)
    {
        var userId = GetUserId();

        var result = await _studySessionService
            .GetAllAsync(userId, query);

        return Ok(result);
    }

    private Guid GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)
                    ?? throw new Exception("UserId not found");

        return Guid.Parse(claim.Value);
    }

    [HttpGet("{id}")]
    [EndpointSummary("Get study session by id")]
    [EndpointDescription("Returns a single study session if it belongs to the authenticated user.")]
    [ProducesResponseType(typeof(StudySessionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userId = GetUserId();
        var result = await _studySessionService.GetByIdAsync(userId, id);
        return Ok(result);
    }

    [HttpPut("{id}")]
    [EndpointSummary("Update study session")]
    [EndpointDescription("Updates a study session if it belongs to the authenticated user.")]
    [ProducesResponseType(typeof(StudySessionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, CreateStudySessionRequest request)
    {
        var userId = GetUserId();
        var result = await _studySessionService.UpdateAsync(userId, id, request);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [EndpointSummary("Delete study session")]
    [EndpointDescription("Deletes a study session if it belongs to the authenticated user.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetUserId();
        await _studySessionService.DeleteAsync(userId, id);
        return NoContent();
    }

    [HttpPost("start")]
    [EndpointSummary("Start study session")]
    [EndpointDescription("Starts a new live study session timer.")]
    [ProducesResponseType(typeof(StudySessionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Start(StartStudySessionRequest request)
    {
        var userId = GetUserId();

        var result = await _studySessionService.StartAsync(userId, request);

        return Ok(result);
    }

    [HttpPost("{id}/stop")]
    [EndpointSummary("Stop study session")]
    [EndpointDescription("Stops an active study session and calculates its duration.")]
    [ProducesResponseType(typeof(StudySessionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Stop(Guid id)
    {
        var userId = GetUserId();

        var result = await _studySessionService.StopAsync(userId, id);

        return Ok(result);
    }
}