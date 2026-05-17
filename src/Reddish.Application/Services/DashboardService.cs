using Reddish.Application.DTOs.Dashboard;
using Reddish.Application.Interfaces;

namespace Reddish.Application.Services;

public class DashboardService
{
    private readonly IStudySessionRepository _studySessionRepository;
    private readonly ISettingsRepository _settingsRepository;

    public DashboardService(
        IStudySessionRepository studySessionRepository,
        ISettingsRepository settingsRepository)
    {
        _studySessionRepository = studySessionRepository;
        _settingsRepository = settingsRepository;
    }

    public async Task<DashboardSummaryResponse> GetSummaryAsync(Guid userId)
    {
        var sessions = await _studySessionRepository.GetByUserIdAsync(userId);

        var settings = await _settingsRepository.GetByUserIdAsync(userId);

        var today = DateTime.UtcNow.Date;
        var weekStart = today.AddDays(-(int)today.DayOfWeek);
        var monthStart = new DateTime(today.Year, today.Month, 1);

        var todayFocusMinutes = sessions
            .Where(s => s.StartedAtUtc.Date == today)
            .Sum(s => s.DurationInMinutes);

        var dailyGoalMinutes = settings?.DailyGoalMinutes ?? 120;

        var dailyGoalProgressPercentage =
            dailyGoalMinutes <= 0
                ? 0
                : Math.Min(100, (double)todayFocusMinutes / dailyGoalMinutes * 100);

        var last7Days = Enumerable.Range(0, 7)
            .Select(i =>
            {
                var date = today.AddDays(-i);

                return new DailyFocusResponse
                {
                    Day = date.ToString("ddd"),
                    Minutes = sessions
                        .Where(s => s.StartedAtUtc.Date == date)
                        .Sum(s => s.DurationInMinutes)
                };
            })
            .Reverse()
            .ToList();

        var categoryBreakdown = sessions
            .Where(s => s.Category != null)
            .GroupBy(s => s.Category!.Name)
            .Select(g => new CategoryBreakdownResponse
            {
                CategoryName = g.Key,
                TotalMinutes = g.Sum(s => s.DurationInMinutes)
            })
            .OrderByDescending(x => x.TotalMinutes)
            .Take(5)
            .ToList();

        var recentSessions = sessions
            .OrderByDescending(s => s.StartedAtUtc)
            .Take(5)
            .Select(s => new RecentSessionResponse
            {
                Title = s.Title,
                DurationInMinutes = s.DurationInMinutes,
                StartedAtUtc = s.StartedAtUtc
            })
            .ToList();

        return new DashboardSummaryResponse
        {
            TotalSessions = sessions.Count,
            TotalFocusMinutes = sessions.Sum(s => s.DurationInMinutes),

            TodayFocusMinutes = todayFocusMinutes,
            ThisWeekFocusMinutes = sessions
                .Where(s => s.StartedAtUtc.Date >= weekStart)
                .Sum(s => s.DurationInMinutes),
            ThisMonthFocusMinutes = sessions
                .Where(s => s.StartedAtUtc.Date >= monthStart)
                .Sum(s => s.DurationInMinutes),

            DailyGoalMinutes = dailyGoalMinutes,
            DailyGoalProgressPercentage = dailyGoalProgressPercentage,
            DailyGoalCompleted = todayFocusMinutes >= dailyGoalMinutes,

            Last7Days = last7Days,
            CategoryBreakdown = categoryBreakdown,
            RecentSessions = recentSessions
        };
    }
}