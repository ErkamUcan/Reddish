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
    public async Task<IActionResult> Create(CreateStudySessionRequest request)
    {
        var userId = GetUserId();
        var result = await _studySessionService.CreateAsync(userId, request);
        return Ok(result);
    }

    [HttpGet]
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
    public async Task<IActionResult> GetById(Guid id)
    {
        var userId = GetUserId();
        var result = await _studySessionService.GetByIdAsync(userId, id);
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, CreateStudySessionRequest request)
    {
        var userId = GetUserId();
        var result = await _studySessionService.UpdateAsync(userId, id, request);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetUserId();
        await _studySessionService.DeleteAsync(userId, id);
        return NoContent();
    }

    [HttpPost("start")]
    public async Task<IActionResult> Start(StartStudySessionRequest request)
    {
        var userId = GetUserId();

        var result = await _studySessionService.StartAsync(userId, request);

        return Ok(result);
    }

    [HttpPost("{id}/stop")]
    public async Task<IActionResult> Stop(Guid id)
    {
        var userId = GetUserId();

        var result = await _studySessionService.StopAsync(userId, id);

        return Ok(result);
    }
}