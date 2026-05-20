namespace Reddish.Application.DTOs.Dashboard;

public class DashboardSummaryResponse
{
    public int TotalSessions { get; set; }

    public int TotalFocusMinutes { get; set; }

    public int TodayFocusMinutes { get; set; }

    public int ThisWeekFocusMinutes { get; set; }

    public int ThisMonthFocusMinutes { get; set; }

    public List<DailyFocusResponse> Last7Days { get; set; } = [];

    public List<CategoryBreakdownResponse> CategoryBreakdown { get; set; } = [];

    public List<RecentSessionResponse> RecentSessions { get; set; } = [];

    public int DailyGoalMinutes { get; set; }

    public double DailyGoalProgressPercentage { get; set; }

    public bool DailyGoalCompleted { get; set; }
    public int CurrentStreak { get; set; }
    public int LongestStreak { get; set; }
    public int WeeklyGoalMinutes { get; set; }
    public double WeeklyGoalProgressPercentage { get; set; }
    public bool WeeklyGoalCompleted { get; set; }
    public int MonthlyGoalMinutes { get; set; }
    public double MonthlyGoalProgressPercentage { get; set; }
    public bool MonthlyGoalCompleted { get; set; }
    public int StreakTargetMinutes { get; set; }
    public int TodayMinutesLeftForStreak { get; set; }
    public bool StreakCompletedToday { get; set; }
}