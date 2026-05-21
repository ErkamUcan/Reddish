using Reddish.Domain.Common;
using Reddish.Domain.Enums;

namespace Reddish.Domain.Entities;

public class Notification : BaseEntity
{
    public Guid UserId { get; set; }

    public NotificationType Type { get; set; }
        = NotificationType.General;

    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public bool IsRead { get; set; } = false;

    public DateTime? ReadAtUtc { get; set; }

    public User? User { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}