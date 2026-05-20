namespace Reddish.Application.DTOs.Settings;

public class UpdateSettingsRequest
{
    public bool MotivationalQuotesEnabled { get; set; }

    public int PreferredPomodoroMinutes { get; set; }

    public int PreferredShortBreakMinutes { get; set; }

    public int PreferredLongBreakMinutes { get; set; }

    public int DailyGoalMinutes { get; set; }

    public bool SoundEnabled { get; set; }
    public int WeeklyGoalMinutes { get; set; }
    public int MonthlyGoalMinutes { get; set; }
    public int StreakTargetMinutes { get; set; }
}