using Reddish.Application.DTOs.Dashboard;
using Reddish.Application.Interfaces;
using Reddish.Application.Common.Exceptions;


namespace Reddish.Application.Services;

public class DashboardService
{
    private readonly IStudySessionRepository _studySessionRepository;

    public DashboardService(IStudySessionRepository studySessionRepository)
    {
        _studySessionRepository = studySessionRepository;
    }

    public async Task<DashboardSummaryResponse> GetSummaryAsync(Guid userId)
    {
        var sessions = await _studySessionRepository.GetByUserIdAsync(userId);

        var today = DateTime.UtcNow.Date;

        var weekStart = today.AddDays(-(int)today.DayOfWeek);

        var monthStart = new DateTime(today.Year, today.Month, 1);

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

            TodayFocusMinutes = sessions
                .Where(s => s.StartedAtUtc.Date == today)
                .Sum(s => s.DurationInMinutes),

            ThisWeekFocusMinutes = sessions
                .Where(s => s.StartedAtUtc.Date >= weekStart)
                .Sum(s => s.DurationInMinutes),

            ThisMonthFocusMinutes = sessions
                .Where(s => s.StartedAtUtc.Date >= monthStart)
                .Sum(s => s.DurationInMinutes),

            Last7Days = last7Days,

            CategoryBreakdown = categoryBreakdown,

            RecentSessions = recentSessions
        };
    }
}