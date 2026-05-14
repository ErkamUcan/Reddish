namespace Reddish.Application.DTOs.StudySession;

public class StudySessionQueryRequest
{
    public Guid? CategoryId { get; set; }

    public DateTime? From { get; set; }

    public DateTime? To { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}