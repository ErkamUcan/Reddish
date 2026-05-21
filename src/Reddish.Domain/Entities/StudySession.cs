using Reddish.Domain.Common;
using Reddish.Domain.Enums;

namespace Reddish.Domain.Entities;

public class StudySession : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public SessionMode Mode { get; set; }
    public DateTime StartedAtUtc { get; set; }
    public DateTime? EndedAtUtc { get; set; }
    public int DurationInMinutes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Category? Category { get; set; }
    public SessionStatus Status { get; set; } = SessionStatus.Completed;
    public DateTime? PausedAtUtc { get; set; }
    public int TotalPausedMinutes { get; set; }
    public string? Notes { get; set; }
    public int? PlannedDurationMinutes { get; set; }
    public bool? CompletedPomodoro { get; set; }
    public Guid? TaskItemId { get; set; }
    public TaskItem? TaskItem { get; set; }
}