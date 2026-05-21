using Reddish.Domain.Entities;

namespace Reddish.Application.Interfaces;

public interface INotificationRepository
{
    Task AddAsync(Notification notification);

    Task<List<Notification>> GetByUserIdAsync(Guid userId);

    Task<Notification?> GetByIdAsync(Guid id);

    Task SaveChangesAsync();

    void Remove(Notification notification);
}