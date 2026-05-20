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

        var streakTargetMinutes = settings?.StreakTargetMinutes ?? 30;

        var qualifiedStudyDays = sessions
            .GroupBy(s => s.StartedAtUtc.Date)
            .Where(g => g.Sum(s => s.DurationInMinutes) >= streakTargetMinutes)
            .Select(g => g.Key)
            .OrderByDescending(d => d)
            .ToList();

        var currentStreak = CalculateCurrentStreak(qualifiedStudyDays);
        var longestStreak = CalculateLongestStreak(qualifiedStudyDays);

        var today = DateTime.UtcNow.Date;
        var weekStart = today.AddDays(-(int)today.DayOfWeek);
        var monthStart = new DateTime(today.Year, today.Month, 1);

        var todayFocusMinutes = sessions
            .Where(s => s.StartedAtUtc.Date == today)
            .Sum(s => s.DurationInMinutes);

        var todayMinutesLeftForStreak = Math.Max(
            0,
             streakTargetMinutes - todayFocusMinutes);

        var streakCompletedToday = todayFocusMinutes >= streakTargetMinutes;

        var dailyGoalMinutes = settings?.DailyGoalMinutes ?? 120;

        var weeklyGoalMinutes = settings?.WeeklyGoalMinutes ?? 600;

        var monthlyGoalMinutes = settings?.MonthlyGoalMinutes ?? 2400;


        var thisWeekFocusMinutes = sessions
            .Where(s => s.StartedAtUtc.Date >= weekStart)
            .Sum(s => s.DurationInMinutes);

        var weeklyGoalProgressPercentage =
            weeklyGoalMinutes <= 0
                ? 0
                : Math.Min(100,
                    (double)thisWeekFocusMinutes / weeklyGoalMinutes * 100);


        var thisMonthFocusMinutes = sessions
            .Where(s => s.StartedAtUtc.Date >= monthStart)
            .Sum(s => s.DurationInMinutes);

        var monthlyGoalProgressPercentage =
            monthlyGoalMinutes <= 0
                ? 0
                : Math.Min(100,
                    (double)thisMonthFocusMinutes / monthlyGoalMinutes * 100);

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

            ThisWeekFocusMinutes = thisWeekFocusMinutes,

            ThisMonthFocusMinutes = thisMonthFocusMinutes,

            WeeklyGoalMinutes = weeklyGoalMinutes,
            WeeklyGoalProgressPercentage = weeklyGoalProgressPercentage,
            WeeklyGoalCompleted = thisWeekFocusMinutes >= weeklyGoalMinutes,

            DailyGoalMinutes = dailyGoalMinutes,
            DailyGoalProgressPercentage = dailyGoalProgressPercentage,
            DailyGoalCompleted = todayFocusMinutes >= dailyGoalMinutes,

            CurrentStreak = currentStreak,
            LongestStreak = longestStreak,

            MonthlyGoalMinutes = monthlyGoalMinutes,
            MonthlyGoalProgressPercentage = monthlyGoalProgressPercentage,
            MonthlyGoalCompleted = thisMonthFocusMinutes >= monthlyGoalMinutes,

            Last7Days = last7Days,
            CategoryBreakdown = categoryBreakdown,
            RecentSessions = recentSessions,

            StreakTargetMinutes = streakTargetMinutes,
            TodayMinutesLeftForStreak = todayMinutesLeftForStreak,
            StreakCompletedToday = streakCompletedToday,
        };
    }

    private static int CalculateCurrentStreak(List<DateTime> studyDays)
    {
        if (studyDays.Count == 0)
            return 0;

        var today = DateTime.UtcNow.Date;
        var yesterday = today.AddDays(-1);

        var streak = 0;

        var expectedDate = studyDays.Contains(today)
            ? today
            : yesterday;

        foreach (var day in studyDays)
        {
            if (day == expectedDate)
            {
                streak++;
                expectedDate = expectedDate.AddDays(-1);
            }
            else if (day < expectedDate)
            {
                break;
            }
        }

        return streak;
    }

    private static int CalculateLongestStreak(List<DateTime> studyDays)
    {
        if (studyDays.Count == 0)
            return 0;

        var orderedDays = studyDays
            .OrderBy(d => d)
            .ToList();

        var longest = 1;
        var current = 1;

        for (var i = 1; i < orderedDays.Count; i++)
        {
            if (orderedDays[i] == orderedDays[i - 1].AddDays(1))
            {
                current++;
                longest = Math.Max(longest, current);
            }
            else
            {
                current = 1;
            }
        }

        return longest;
    }
}