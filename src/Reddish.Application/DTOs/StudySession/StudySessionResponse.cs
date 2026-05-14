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
}