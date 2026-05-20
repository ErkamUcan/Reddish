namespace Reddish.Application.DTOs.Statistics;

public class WeeklyStatisticsResponse
{
    public int TotalMinutes { get; set; }
    public int SessionCount { get; set; }
    public double AverageMinutesPerDay { get; set; }
    public string BestDay { get; set; } = string.Empty;
    public int BestDayMinutes { get; set; }
}