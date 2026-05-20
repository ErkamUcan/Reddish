namespace Reddish.Application.DTOs.Reports;

public class WeeklyReportResponse
{
    public int TotalMinutes { get; set; }

    public int SessionCount { get; set; }

    public int CurrentStreak { get; set; }

    public string TopCategory { get; set; } = string.Empty;

    public int TopCategoryMinutes { get; set; }

    public double GoalCompletionPercentage { get; set; }

    public string BestDay { get; set; } = string.Empty;
}