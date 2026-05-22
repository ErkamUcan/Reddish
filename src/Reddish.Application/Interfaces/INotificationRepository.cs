using Reddish.Domain.Entities;
using Reddish.Domain.Enums;
namespace Reddish.Application.Interfaces;

public interface INotificationRepository
{
    Task AddAsync(Notification notification);

    Task<List<Notification>> GetByUserIdAsync(Guid userId);

    Task<Notification?> GetByIdAsync(Guid id);

    Task SaveChangesAsync();

    void Remove(Notification notification);
    Task<bool> ExistsAsync(Guid userId, NotificationType type, DateTime date);
}