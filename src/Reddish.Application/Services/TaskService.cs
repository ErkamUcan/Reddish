using Reddish.Application.DTOs.Tasks;
using Reddish.Application.Interfaces;
using Reddish.Domain.Entities;
using Reddish.Domain.Enums;
using Reddish.Application.Common.Exceptions;

namespace Reddish.Application.Services;

public class TaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<TaskResponse> CreateAsync(
        Guid userId,
        CreateTaskRequest request)
    {
        var task = new TaskItem
        {
            UserId = userId,
            CategoryId = request.CategoryId,
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            DueDateUtc = request.DueDateUtc,
            EstimatedMinutes = request.EstimatedMinutes
        };

        await _taskRepository.AddAsync(task);
        await _taskRepository.SaveChangesAsync();

        return MapToResponse(task);
    }

    public async Task<List<TaskResponse>> GetAllAsync(Guid userId)
    {
        var tasks = await _taskRepository.GetByUserIdAsync(userId);

        return tasks
            .Select(MapToResponse)
            .ToList();
    }

    public async Task<TaskResponse> CompleteAsync(Guid taskId, Guid userId)
    {
        var task = await _taskRepository.GetByIdAsync(taskId)
            ?? throw new NotFoundException("Task not found");

        if (task.UserId != userId)
            throw new ForbiddenException("Forbidden");

        task.Status = StudyTaskStatus.Completed;
        task.CompletedAtUtc = DateTime.UtcNow;

        await _taskRepository.SaveChangesAsync();

        return MapToResponse(task);
    }

    public async Task DeleteAsync(Guid taskId, Guid userId)
    {
        var task = await _taskRepository.GetByIdAsync(taskId)
            ?? throw new NotFoundException("Task not found");

        if (task.UserId != userId)
            throw new ForbiddenException("Forbidden");

        _taskRepository.Remove(task);

        await _taskRepository.SaveChangesAsync();
    }

    private static TaskResponse MapToResponse(TaskItem task)
    {
        return new TaskResponse
        {
            Id = task.Id,
            CategoryId = task.CategoryId,
            CategoryName = task.Category?.Name,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            Priority = task.Priority,
            DueDateUtc = task.DueDateUtc,
            CompletedAtUtc = task.CompletedAtUtc,
            EstimatedMinutes = task.EstimatedMinutes,
            CreatedAt = task.CreatedAt
        };
    }
}