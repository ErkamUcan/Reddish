namespace Reddish.Application.DTOs.Reports;

public class MonthlyReportResponse
{
    public int TotalMinutes { get; set; }

    public int SessionCount { get; set; }

    public string TopCategory { get; set; } = string.Empty;

    public int TopCategoryMinutes { get; set; }

    public double GoalCompletionPercentage { get; set; }

    public DateTime? BestDay { get; set; }

    public int BestDayMinutes { get; set; }
}