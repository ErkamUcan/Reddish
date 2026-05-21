using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reddish.Application.Common.Responses;
using Reddish.Application.DTOs.Tasks;
using Reddish.Application.Services;
using Asp.Versioning;

namespace Reddish.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class TasksController : BaseApiController
{
    private readonly TaskService _taskService;

    public TasksController(TaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpPost]
    [EndpointSummary("Create task")]
    [EndpointDescription("Creates a new task for the authenticated user.")]
    [ProducesResponseType(typeof(ApiResponse<TaskResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create(CreateTaskRequest request)
    {
        var result = await _taskService.CreateAsync(UserId, request);

        return Ok(ApiResponse<TaskResponse>.Ok(
            result,
            "Task created successfully"
        ));
    }

    [HttpGet]
    [EndpointSummary("Get all tasks")]
    [EndpointDescription("Returns all tasks for the authenticated user.")]
    [ProducesResponseType(typeof(ApiResponse<List<TaskResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _taskService.GetAllAsync(UserId);

        return Ok(ApiResponse<List<TaskResponse>>.Ok(
            result,
            "Tasks retrieved successfully"
        ));
    }

    [HttpPut("{taskId}/complete")]
    [EndpointSummary("Complete task")]
    [EndpointDescription("Marks a task as completed.")]
    [ProducesResponseType(typeof(ApiResponse<TaskResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Complete(Guid taskId)
    {
        var result = await _taskService.CompleteAsync(taskId, UserId);

        return Ok(ApiResponse<TaskResponse>.Ok(
            result,
            "Task completed successfully"
        ));
    }

    [HttpDelete("{taskId}")]
    [EndpointSummary("Delete task")]
    [EndpointDescription("Deletes a task.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Delete(Guid taskId)
    {
        await _taskService.DeleteAsync(taskId, UserId);

        return Ok(ApiResponse<string>.Ok(
            "Task deleted successfully"
        ));
    }
}