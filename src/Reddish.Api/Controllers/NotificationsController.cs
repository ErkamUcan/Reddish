using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reddish.Application.Common.Responses;
using Reddish.Application.DTOs.Notifications;
using Reddish.Application.Services;
using Asp.Versioning;

namespace Reddish.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class NotificationsController : BaseApiController
{
    private readonly NotificationService _notificationService;

    public NotificationsController(NotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpGet]
    [EndpointSummary("Get notifications")]
    [EndpointDescription("Returns notifications for the authenticated user.")]
    [ProducesResponseType(typeof(ApiResponse<List<NotificationResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _notificationService.GetAllAsync(UserId);

        return Ok(ApiResponse<List<NotificationResponse>>.Ok(
            result,
            "Notifications retrieved successfully"
        ));
    }

    [HttpPut("{id}/read")]
    [EndpointSummary("Mark notification as read")]
    [EndpointDescription("Marks a notification as read.")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> MarkAsRead(Guid id)
    {
        await _notificationService.MarkAsReadAsync(id, UserId);

        return Ok(ApiResponse<string>.Ok(
            "Notification marked as read"
        ));
    }

    [HttpDelete("{id}")]
    [EndpointSummary("Delete notification")]
    [EndpointDescription("Deletes a notification.")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _notificationService.DeleteAsync(id, UserId);

        return Ok(ApiResponse<string>.Ok(
            "Notification deleted successfully"
        ));
    }

    [HttpPost("test")]
    [EndpointSummary("Create test notification")]
    [EndpointDescription("Creates a test notification for the authenticated user.")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateTest()
    {
        await _notificationService.CreateTestNotificationAsync(UserId);

        return Ok(ApiResponse<string>.Ok(
            "Test notification created successfully"
        ));
    }
}