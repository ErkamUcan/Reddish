using Reddish.Application.DTOs.Notifications;
using Reddish.Application.Interfaces;
using Reddish.Domain.Entities;
using Reddish.Domain.Enums;
using Reddish.Application.Common.Exceptions;

namespace Reddish.Application.Services;

public class NotificationService
{
    private readonly INotificationRepository _notificationRepository;

    public NotificationService(INotificationRepository notificationRepository)
    {
        _notificationRepository = notificationRepository;
    }

    public async Task<List<NotificationResponse>> GetAllAsync(Guid userId)
    {
        var notifications =
            await _notificationRepository.GetByUserIdAsync(userId);

        return notifications
            .Select(n => new NotificationResponse
            {
                Id = n.Id,
                Type = n.Type,
                Title = n.Title,
                Message = n.Message,
                IsRead = n.IsRead,
                ReadAtUtc = n.ReadAtUtc
            })
            .ToList();
    }

    public async Task MarkAsReadAsync(Guid notificationId, Guid userId)
    {
        var notification =
            await _notificationRepository.GetByIdAsync(notificationId)
            ?? throw new NotFoundException("Notification not found");

        if (notification.UserId != userId)
            throw new ForbiddenException("Forbidden");

        notification.IsRead = true;
        notification.ReadAtUtc = DateTime.UtcNow;

        await _notificationRepository.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid notificationId, Guid userId)
    {
        var notification =
            await _notificationRepository.GetByIdAsync(notificationId)
            ?? throw new NotFoundException("Notification not found");

        if (notification.UserId != userId)
            throw new ForbiddenException("Forbidden");

        _notificationRepository.Remove(notification);

        await _notificationRepository.SaveChangesAsync();
    }

    public async Task CreateTestNotificationAsync(Guid userId)
    {
        var notification = new Notification
        {
            UserId = userId,
            Type = NotificationType.General,
            Title = "Test Notification",
            Message = "This is a test notification from Reddish."
        };

        await _notificationRepository.AddAsync(notification);

        await _notificationRepository.SaveChangesAsync();
    }
}