using Moq;
using Reddish.Application.Common.Exceptions;
using Reddish.Application.Interfaces;
using Reddish.Application.Services;
using Reddish.Domain.Entities;
using Reddish.Domain.Enums;
using Xunit;

namespace Reddish.Tests.Services;

public class NotificationServiceTests
{
    private readonly Mock<INotificationRepository> _notificationRepositoryMock = new();
    private readonly NotificationService _service;

    public NotificationServiceTests()
    {
        _service = new NotificationService(_notificationRepositoryMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_Should_Return_User_Notifications()
    {
        var userId = Guid.NewGuid();

        var notifications = new List<Notification>
        {
            new()
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Type = NotificationType.General,
                Title = "Test",
                Message = "Message",
                IsRead = false
            }
        };

        _notificationRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(notifications);

        var result = await _service.GetAllAsync(userId);

        Assert.Single(result);
        Assert.Equal("Test", result[0].Title);
    }

    [Fact]
    public async Task MarkAsReadAsync_Should_Throw_NotFound_When_Notification_Does_Not_Exist()
    {
        _notificationRepositoryMock
            .Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Notification?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.MarkAsReadAsync(Guid.NewGuid(), Guid.NewGuid()));
    }

    [Fact]
    public async Task MarkAsReadAsync_Should_Throw_Unauthorized_When_Notification_Belongs_To_Another_User()
    {
        var ownerId = Guid.NewGuid();
        var anotherUserId = Guid.NewGuid();

        var notification = new Notification
        {
            Id = Guid.NewGuid(),
            UserId = ownerId,
            Title = "Private",
            Message = "Private message"
        };

        _notificationRepositoryMock
            .Setup(x => x.GetByIdAsync(notification.Id))
            .ReturnsAsync(notification);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _service.MarkAsReadAsync(notification.Id, anotherUserId));
    }

    [Fact]
    public async Task MarkAsReadAsync_Should_Mark_Notification_As_Read_When_User_Is_Owner()
    {
        var userId = Guid.NewGuid();

        var notification = new Notification
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = "Reminder",
            Message = "Study today",
            IsRead = false
        };

        _notificationRepositoryMock
            .Setup(x => x.GetByIdAsync(notification.Id))
            .ReturnsAsync(notification);

        await _service.MarkAsReadAsync(notification.Id, userId);

        Assert.True(notification.IsRead);
        Assert.NotNull(notification.ReadAtUtc);

        _notificationRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_Should_Throw_Unauthorized_When_Notification_Belongs_To_Another_User()
    {
        var ownerId = Guid.NewGuid();
        var anotherUserId = Guid.NewGuid();

        var notification = new Notification
        {
            Id = Guid.NewGuid(),
            UserId = ownerId,
            Title = "Private",
            Message = "Private message"
        };

        _notificationRepositoryMock
            .Setup(x => x.GetByIdAsync(notification.Id))
            .ReturnsAsync(notification);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _service.DeleteAsync(notification.Id, anotherUserId));
    }
}