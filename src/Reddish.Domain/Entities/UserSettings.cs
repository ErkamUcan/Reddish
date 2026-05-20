using Reddish.Domain.Common;

namespace Reddish.Domain.Entities;

public class UserSettings : BaseEntity
{
    public Guid UserId { get; set; }

    public bool MotivationalQuotesEnabled { get; set; } = true;

    public int PreferredPomodoroMinutes { get; set; } = 25;

    public int PreferredShortBreakMinutes { get; set; } = 5;

    public int PreferredLongBreakMinutes { get; set; } = 15;

    public int DailyGoalMinutes { get; set; } = 120;

    public bool SoundEnabled { get; set; } = true;

    public User? User { get; set; }
    public int WeeklyGoalMinutes { get; set; } = 600;
    public int MonthlyGoalMinutes { get; set; } = 2400;
    public int StreakTargetMinutes { get; set; } = 30;

}