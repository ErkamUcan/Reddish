using Reddish.Domain.Enums;

namespace Reddish.Application.DTOs.StudySession;

public class CreateStudySessionRequest
{
    public Guid CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public SessionMode Mode { get; set; }
    public DateTime StartedAtUtc { get; set; }
    public DateTime EndedAtUtc { get; set; }
    public string? Notes { get; set; }
    public int? PlannedDurationMinutes { get; set; }
    public Guid? TaskItemId { get; set; }
}