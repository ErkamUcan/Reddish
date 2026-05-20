using Reddish.Domain.Common;
using Reddish.Domain.Enums;

namespace Reddish.Domain.Entities;

public class TaskItem : BaseEntity
{
    public Guid UserId { get; set; }

    public Guid? CategoryId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public StudyTaskStatus Status { get; set; } = StudyTaskStatus.Pending;

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public DateTime? DueDateUtc { get; set; }

    public DateTime? CompletedAtUtc { get; set; }

    public int? EstimatedMinutes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }

    public Category? Category { get; set; }
}