using Moq;
using Reddish.Application.Common.Exceptions;
using Reddish.Application.DTOs.Tasks;
using Reddish.Application.Interfaces;
using Reddish.Application.Services;
using Reddish.Domain.Entities;
using Reddish.Domain.Enums;
using Xunit;

namespace Reddish.Tests.Services;

public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _taskRepositoryMock = new();
    private readonly TaskService _service;

    public TaskServiceTests()
    {
        _service = new TaskService(_taskRepositoryMock.Object);
    }

    [Fact]
    public async Task CreateAsync_Should_Create_Task()
    {
        var userId = Guid.NewGuid();

        var request = new CreateTaskRequest
        {
            Title = "Study math",
            Description = "Chapter 1",
            Priority = TaskPriority.Medium,
            EstimatedMinutes = 45
        };

        var result = await _service.CreateAsync(userId, request);

        Assert.Equal("Study math", result.Title);
        Assert.Equal(TaskPriority.Medium, result.Priority);
        Assert.Equal(45, result.EstimatedMinutes);

        _taskRepositoryMock.Verify(x => x.AddAsync(It.IsAny<TaskItem>()), Times.Once);
        _taskRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CompleteAsync_Should_Throw_NotFound_When_Task_Does_Not_Exist()
    {
        _taskRepositoryMock
            .Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((TaskItem?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.CompleteAsync(Guid.NewGuid(), Guid.NewGuid()));
    }

    [Fact]
    public async Task CompleteAsync_Should_Throw_Unauthorized_When_Task_Belongs_To_Another_User()
    {
        var ownerId = Guid.NewGuid();
        var anotherUserId = Guid.NewGuid();

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            UserId = ownerId,
            Title = "Private task"
        };

        _taskRepositoryMock
            .Setup(x => x.GetByIdAsync(task.Id))
            .ReturnsAsync(task);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _service.CompleteAsync(task.Id, anotherUserId));
    }

    [Fact]
    public async Task CompleteAsync_Should_Complete_Task_When_User_Is_Owner()
    {
        var userId = Guid.NewGuid();

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = "Task",
            Status = StudyTaskStatus.Pending
        };

        _taskRepositoryMock
            .Setup(x => x.GetByIdAsync(task.Id))
            .ReturnsAsync(task);

        var result = await _service.CompleteAsync(task.Id, userId);

        Assert.Equal(StudyTaskStatus.Completed, result.Status);
        Assert.NotNull(result.CompletedAtUtc);

        _taskRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_Should_Throw_Unauthorized_When_Task_Belongs_To_Another_User()
    {
        var ownerId = Guid.NewGuid();
        var anotherUserId = Guid.NewGuid();

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            UserId = ownerId,
            Title = "Private task"
        };

        _taskRepositoryMock
            .Setup(x => x.GetByIdAsync(task.Id))
            .ReturnsAsync(task);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _service.DeleteAsync(task.Id, anotherUserId));
    }
}