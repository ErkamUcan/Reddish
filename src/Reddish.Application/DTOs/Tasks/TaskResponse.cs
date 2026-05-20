using Reddish.Domain.Enums;

namespace Reddish.Application.DTOs.Tasks;

public class TaskResponse
{
    public Guid Id { get; set; }

    public Guid? CategoryId { get; set; }

    public string? CategoryName { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public StudyTaskStatus Status { get; set; }

    public TaskPriority Priority { get; set; }

    public DateTime? DueDateUtc { get; set; }

    public DateTime? CompletedAtUtc { get; set; }

    public int? EstimatedMinutes { get; set; }

    public DateTime CreatedAt { get; set; }
}