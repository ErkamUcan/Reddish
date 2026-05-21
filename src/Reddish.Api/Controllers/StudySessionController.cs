using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reddish.Application.Common.Responses;
using Reddish.Application.DTOs.StudySession;
using Reddish.Application.Services;
using System.Security.Claims;
using Asp.Versioning;

namespace Reddish.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class StudySessionController : BaseApiController
{
    private readonly StudySessionService _studySessionService;

    public StudySessionController(StudySessionService studySessionService)
    {
        _studySessionService = studySessionService;
    }

    [HttpPost]
    [EndpointSummary("Create study session")]
    [EndpointDescription("Creates a new study session for the authenticated user.")]
    [ProducesResponseType(typeof(ApiResponse<StudySessionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create(CreateStudySessionRequest request)
    {
        var userId = UserId;

        var result = await _studySessionService.CreateAsync(userId, request);

        return Ok(ApiResponse<StudySessionResponse>.Ok(
            result,
            "Study session created successfully"
        ));
    }

    [HttpGet]
    [EndpointSummary("Get study sessions")]
    [EndpointDescription("Returns paginated and filtered study sessions for the authenticated user.")]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<StudySessionResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll(
        [FromQuery] StudySessionQueryRequest query)
    {
        var userId = UserId;

        var result = await _studySessionService
            .GetAllAsync(userId, query);

        return Ok(ApiResponse<PagedResponse<StudySessionResponse>>.Ok(
            result,
            "Study sessions retrieved successfully"
        ));
    }

    [HttpGet("{id}")]
    [EndpointSummary("Get study session by id")]
    [EndpointDescription("Returns a single study session if it belongs to the authenticated user.")]
    [ProducesResponseType(typeof(ApiResponse<StudySessionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userId = UserId;

        var result = await _studySessionService.GetByIdAsync(userId, id);

        return Ok(ApiResponse<StudySessionResponse>.Ok(
            result,
            "Study session retrieved successfully"
        ));
    }

    [HttpPut("{id}")]
    [EndpointSummary("Update study session")]
    [EndpointDescription("Updates a study session if it belongs to the authenticated user.")]
    [ProducesResponseType(typeof(ApiResponse<StudySessionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        CreateStudySessionRequest request)
    {
        var userId = UserId;

        var result = await _studySessionService
            .UpdateAsync(userId, id, request);

        return Ok(ApiResponse<StudySessionResponse>.Ok(
            result,
            "Study session updated successfully"
        ));
    }

    [HttpDelete("{id}")]
    [EndpointSummary("Delete study session")]
    [EndpointDescription("Deletes a study session if it belongs to the authenticated user.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = UserId;

        await _studySessionService.DeleteAsync(userId, id);

        return NoContent();
    }

    [HttpPost("start")]
    [EndpointSummary("Start study session")]
    [EndpointDescription("Starts a new live study session timer.")]
    [ProducesResponseType(typeof(ApiResponse<StudySessionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Start(StartStudySessionRequest request)
    {
        var userId = UserId;

        var result = await _studySessionService.StartAsync(userId, request);

        return Ok(ApiResponse<StudySessionResponse>.Ok(
            result,
            "Study session started successfully"
        ));
    }

    [HttpPost("{id}/stop")]
    [EndpointSummary("Stop study session")]
    [EndpointDescription("Stops an active study session and calculates its duration.")]
    [ProducesResponseType(typeof(ApiResponse<StudySessionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Stop(Guid id)
    {
        var userId = UserId;

        var result = await _studySessionService.StopAsync(userId, id);

        return Ok(ApiResponse<StudySessionResponse>.Ok(
            result,
            "Study session stopped successfully"
        ));
    }

    [HttpGet("active")]
    [EndpointSummary("Get active study session")]
    [EndpointDescription("Returns the currently active study session for the authenticated user.")]
    [ProducesResponseType(typeof(ApiResponse<StudySessionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetActive()
    {
        var result = await _studySessionService
            .GetActiveSessionAsync(UserId);

        return Ok(ApiResponse<StudySessionResponse?>.Ok(
            result,
            "Active study session retrieved successfully"
        ));
    }

    [HttpPost("{id}/pause")]
    [EndpointSummary("Pause study session")]
    [EndpointDescription("Pauses an active study session.")]
    [ProducesResponseType(typeof(ApiResponse<StudySessionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Pause(Guid id)
    {
        var result = await _studySessionService.PauseAsync(UserId, id);

        return Ok(ApiResponse<StudySessionResponse>.Ok(
            result,
            "Study session paused successfully"
        ));
    }

    [HttpPost("{id}/resume")]
    [EndpointSummary("Resume study session")]
    [EndpointDescription("Resumes a paused study session.")]
    [ProducesResponseType(typeof(ApiResponse<StudySessionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Resume(Guid id)
    {
        var result = await _studySessionService.ResumeAsync(UserId, id);

        return Ok(ApiResponse<StudySessionResponse>.Ok(
            result,
            "Study session resumed successfully"
        ));
    }

}