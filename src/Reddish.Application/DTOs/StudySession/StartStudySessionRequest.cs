using Reddish.Domain.Enums;

namespace Reddish.Application.DTOs.StudySession;

public class StartStudySessionRequest
{
    public Guid CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public SessionMode Mode { get; set; }
    public string? Notes { get; set; }
    public int? PlannedDurationMinutes { get; set; }
    public Guid? TaskItemId { get; set; }
}