namespace Reddish.Application.DTOs.Statistics;

public class HeatmapDayResponse
{
    public DateTime Date { get; set; }

    public int TotalMinutes { get; set; }

    public int SessionCount { get; set; }

    public int Intensity { get; set; }
}