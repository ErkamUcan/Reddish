using Reddish.Application.Interfaces;
using Reddish.Domain.Entities;
using Reddish.Domain.Enums;

namespace Reddish.Application.Jobs;

public class NotificationJobs
{
    private readonly IUserRepository _userRepository;
    private readonly IStudySessionRepository _studySessionRepository;
    private readonly INotificationRepository _notificationRepository;
    private readonly IAppLogger<NotificationJobs> _logger;

    public NotificationJobs(
        IUserRepository userRepository,
        IStudySessionRepository studySessionRepository,
        INotificationRepository notificationRepository,
        IAppLogger<NotificationJobs> logger)
    {
        _userRepository = userRepository;
        _studySessionRepository = studySessionRepository;
        _notificationRepository = notificationRepository;
        _logger = logger;
    }

    public async Task RunDailyReminderAsync()
    {
        var users = await _userRepository.GetAllAsync();

        foreach (var user in users)
        {
            var hasStudiedToday =
                await _studySessionRepository
                    .HasSessionOnDateAsync(user.Id, DateTime.UtcNow);

            if (hasStudiedToday)
                continue;

            var alreadySentToday =
                await _notificationRepository.ExistsAsync(
                    user.Id,
                    NotificationType.StreakReminder,
                    DateTime.UtcNow);

            if (alreadySentToday)
                continue;


            var notification = new Notification
            {
                UserId = user.Id,
                Type = NotificationType.StreakReminder,
                Title = "Daily Study Reminder",
                Message =
                    "You have not studied today. Keep your streak alive!"
            };

            await _notificationRepository.AddAsync(notification);
        }

        await _notificationRepository.SaveChangesAsync();

        _logger.LogInformation(
            $"Daily reminder job executed at {DateTime.UtcNow}");
    }
}