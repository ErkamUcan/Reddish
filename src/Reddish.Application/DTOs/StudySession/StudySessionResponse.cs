using Reddish.Domain.Enums;

namespace Reddish.Application.DTOs.StudySession;

public class StudySessionResponse
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public SessionMode Mode { get; set; }
    public DateTime StartedAtUtc { get; set; }
    public DateTime? EndedAtUtc { get; set; }
    public int DurationInMinutes { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public SessionStatus Status { get; set; }
    public DateTime? PausedAtUtc { get; set; }
    public int TotalPausedMinutes { get; set; }
    public string? Notes { get; set; }
    public int? PlannedDurationMinutes { get; set; }
    public bool? CompletedPomodoro { get; set; }
    public Guid? TaskItemId { get; set; }
    public string? TaskTitle { get; set; }
}