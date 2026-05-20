namespace Reddish.Application.DTOs.Statistics;

public class CategoryStatisticsResponse
{
    public string CategoryName { get; set; } = string.Empty;
    public int TotalMinutes { get; set; }
    public int SessionCount { get; set; }
}