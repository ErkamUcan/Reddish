using Reddish.Domain.Common;

namespace Reddish.Domain.Entities;

public class UserSettings : BaseEntity
{
    public Guid UserId { get; set; }
    public bool MotivationalQuotesEnabled { get; set; } = true;
    public int PrefferedPomodoroMinutes { get; set; } = 25;
    public int PrefferedShortBreakMinutes { get; set; } = 5;
}

