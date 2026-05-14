namespace Reddish.Application.DTOs.Dashboard;

public class RecentSessionResponse
{
    public string Title { get; set; } = string.Empty;

    public int DurationInMinutes { get; set; }

    public DateTime StartedAtUtc { get; set; }
}