using Reddish.Application.DTOs.Reports;
using Reddish.Application.Interfaces;

namespace Reddish.Application.Services;

public class ReportsService
{
    private readonly IStudySessionRepository _studySessionRepository;
    private readonly ISettingsRepository _settingsRepository;

    public ReportsService(
        IStudySessionRepository studySessionRepository,
        ISettingsRepository settingsRepository)
    {
        _studySessionRepository = studySessionRepository;
        _settingsRepository = settingsRepository;
    }

    public async Task<WeeklyReportResponse> GetWeeklyReportAsync(Guid userId)
    {
        var sessions = await _studySessionRepository.GetByUserIdAsync(userId);

        var settings = await _settingsRepository.GetByUserIdAsync(userId);

        var today = DateTime.UtcNow.Date;
        var weekStart = today.AddDays(-(int)today.DayOfWeek);

        var weekSessions = sessions
            .Where(s => s.StartedAtUtc.Date >= weekStart)
            .ToList();

        var totalMinutes = weekSessions.Sum(s => s.DurationInMinutes);

        var topCategory = weekSessions
            .Where(s => s.Category != null)
            .GroupBy(s => s.Category!.Name)
            .Select(g => new
            {
                Category = g.Key,
                Minutes = g.Sum(s => s.DurationInMinutes)
            })
            .OrderByDescending(x => x.Minutes)
            .FirstOrDefault();

        var bestDay = weekSessions
            .GroupBy(s => s.StartedAtUtc.Date)
            .Select(g => new
            {
                Day = g.Key.ToString("dddd"),
                Minutes = g.Sum(s => s.DurationInMinutes)
            })
            .OrderByDescending(x => x.Minutes)
            .FirstOrDefault();

        var weeklyGoal =
            (settings?.DailyGoalMinutes ?? 120) * 7;

        var goalCompletion =
            weeklyGoal <= 0
                ? 0
                : Math.Min(100, (double)totalMinutes / weeklyGoal * 100);

        return new WeeklyReportResponse
        {
            TotalMinutes = totalMinutes,
            SessionCount = weekSessions.Count,
            CurrentStreak = 0,
            TopCategory = topCategory?.Category ?? string.Empty,
            TopCategoryMinutes = topCategory?.Minutes ?? 0,
            GoalCompletionPercentage = Math.Round(goalCompletion, 2),
            BestDay = bestDay?.Day ?? string.Empty
        };
    }

    public async Task<MonthlyReportResponse> GetMonthlyReportAsync(Guid userId)
    {
        var sessions = await _studySessionRepository.GetByUserIdAsync(userId);
        var settings = await _settingsRepository.GetByUserIdAsync(userId);

        var today = DateTime.UtcNow.Date;
        var monthStart = new DateTime(today.Year, today.Month, 1);

        var monthSessions = sessions
            .Where(s => s.StartedAtUtc.Date >= monthStart)
            .ToList();

        var totalMinutes = monthSessions.Sum(s => s.DurationInMinutes);

        var topCategory = monthSessions
            .Where(s => s.Category != null)
            .GroupBy(s => s.Category!.Name)
            .Select(g => new
            {
                Category = g.Key,
                Minutes = g.Sum(s => s.DurationInMinutes)
            })
            .OrderByDescending(x => x.Minutes)
            .FirstOrDefault();

        var bestDay = monthSessions
            .GroupBy(s => s.StartedAtUtc.Date)
            .Select(g => new
            {
                Date = g.Key,
                Minutes = g.Sum(s => s.DurationInMinutes)
            })
            .OrderByDescending(x => x.Minutes)
            .FirstOrDefault();

        var monthlyGoal = settings?.MonthlyGoalMinutes ?? 2400;

        var goalCompletion =
            monthlyGoal <= 0
                ? 0
                : Math.Min(100, (double)totalMinutes / monthlyGoal * 100);

        return new MonthlyReportResponse
        {
            TotalMinutes = totalMinutes,
            SessionCount = monthSessions.Count,
            TopCategory = topCategory?.Category ?? string.Empty,
            TopCategoryMinutes = topCategory?.Minutes ?? 0,
            GoalCompletionPercentage = Math.Round(goalCompletion, 2),
            BestDay = bestDay?.Date,
            BestDayMinutes = bestDay?.Minutes ?? 0
        };
    }
}