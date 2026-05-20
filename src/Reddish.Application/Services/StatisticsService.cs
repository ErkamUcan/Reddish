using Reddish.Application.DTOs.Statistics;
using Reddish.Application.Interfaces;

namespace Reddish.Application.Services;

public class StatisticsService
{
    private readonly IStudySessionRepository _studySessionRepository;

    public StatisticsService(IStudySessionRepository studySessionRepository)
    {
        _studySessionRepository = studySessionRepository;
    }

    public async Task<WeeklyStatisticsResponse> GetWeeklyAsync(Guid userId)
    {
        var sessions = await _studySessionRepository.GetByUserIdAsync(userId);

        var today = DateTime.UtcNow.Date;
        var weekStart = today.AddDays(-(int)today.DayOfWeek);

        var weekSessions = sessions
            .Where(s => s.StartedAtUtc.Date >= weekStart)
            .ToList();

        var dailyGroups = weekSessions
            .GroupBy(s => s.StartedAtUtc.Date)
            .Select(g => new
            {
                Date = g.Key,
                Minutes = g.Sum(s => s.DurationInMinutes)
            })
            .OrderByDescending(x => x.Minutes)
            .ToList();

        var bestDay = dailyGroups.FirstOrDefault();

        return new WeeklyStatisticsResponse
        {
            TotalMinutes = weekSessions.Sum(s => s.DurationInMinutes),
            SessionCount = weekSessions.Count,
            AverageMinutesPerDay = Math.Round(weekSessions.Sum(s => s.DurationInMinutes) / 7.0, 2),
            BestDay = bestDay?.Date.ToString("ddd") ?? string.Empty,
            BestDayMinutes = bestDay?.Minutes ?? 0
        };
    }

    public async Task<MonthlyStatisticsResponse> GetMonthlyAsync(Guid userId)
    {
        var sessions = await _studySessionRepository.GetByUserIdAsync(userId);

        var today = DateTime.UtcNow.Date;
        var monthStart = new DateTime(today.Year, today.Month, 1);

        var monthSessions = sessions
            .Where(s => s.StartedAtUtc.Date >= monthStart)
            .ToList();

        var dailyGroups = monthSessions
            .GroupBy(s => s.StartedAtUtc.Date)
            .Select(g => new
            {
                Date = g.Key,
                Minutes = g.Sum(s => s.DurationInMinutes)
            })
            .OrderByDescending(x => x.Minutes)
            .ToList();

        var bestDay = dailyGroups.FirstOrDefault();

        return new MonthlyStatisticsResponse
        {
            TotalMinutes = monthSessions.Sum(s => s.DurationInMinutes),
            SessionCount = monthSessions.Count,
            AverageMinutesPerDay = Math.Round(monthSessions.Sum(s => s.DurationInMinutes) / (double)today.Day, 2),
            BestDay = bestDay?.Date,
            BestDayMinutes = bestDay?.Minutes ?? 0
        };
    }

    public async Task<List<CategoryStatisticsResponse>> GetCategoryBreakdownAsync(Guid userId)
    {
        var sessions = await _studySessionRepository.GetByUserIdAsync(userId);

        return sessions
            .Where(s => s.Category != null)
            .GroupBy(s => s.Category!.Name)
            .Select(g => new CategoryStatisticsResponse
            {
                CategoryName = g.Key,
                TotalMinutes = g.Sum(s => s.DurationInMinutes),
                SessionCount = g.Count()
            })
            .OrderByDescending(x => x.TotalMinutes)
            .ToList();
    }

    public async Task<List<HeatmapDayResponse>> GetHeatmapAsync(Guid userId, int year)
    {
        var sessions = await _studySessionRepository.GetByUserIdAsync(userId);

        var heatmap = sessions
            .Where(s => s.StartedAtUtc.Year == year)
            .GroupBy(s => s.StartedAtUtc.Date)
            .Select(g =>
            {
                var totalMinutes = g.Sum(s => s.DurationInMinutes);

                int intensity = totalMinutes switch
                {
                    <= 0 => 0,
                    <= 30 => 1,
                    <= 60 => 2,
                    <= 120 => 3,
                    <= 240 => 4,
                    _ => 5
                };

                return new HeatmapDayResponse
                {
                    Date = g.Key,
                    TotalMinutes = totalMinutes,
                    SessionCount = g.Count(),
                    Intensity = intensity
                };
            })
            .OrderBy(x => x.Date)
            .ToList();

        return heatmap;
    }
}