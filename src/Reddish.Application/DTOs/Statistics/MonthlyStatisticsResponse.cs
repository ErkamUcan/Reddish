namespace Reddish.Application.DTOs.Statistics;

public class MonthlyStatisticsResponse
{
    public int TotalMinutes { get; set; }
    public int SessionCount { get; set; }
    public double AverageMinutesPerDay { get; set; }
    public int BestDayMinutes { get; set; }
    public DateTime? BestDay { get; set; }
}