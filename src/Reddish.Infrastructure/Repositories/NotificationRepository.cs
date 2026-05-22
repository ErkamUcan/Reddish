using Microsoft.EntityFrameworkCore;
using Reddish.Application.Interfaces;
using Reddish.Domain.Entities;
using Reddish.Infrastructure.Persistence;
using Reddish.Domain.Enums;

namespace Reddish.Infrastructure.Repositories;

public class NotificationRepository : INotificationRepository
{
    private readonly AppDbContext _context;

    public NotificationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Notification notification)
    {
        await _context.Notifications.AddAsync(notification);
    }

    public async Task<List<Notification>> GetByUserIdAsync(Guid userId)
    {
        return await _context.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task<Notification?> GetByIdAsync(Guid id)
    {
        return await _context.Notifications
            .FirstOrDefaultAsync(n => n.Id == id);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public void Remove(Notification notification)
    {
        _context.Notifications.Remove(notification);
    }

    public async Task<bool> ExistsAsync(
    Guid userId,
    NotificationType type,
    DateTime date)
    {
        var dayStart = date.Date;
        var dayEnd = dayStart.AddDays(1);

        return await _context.Notifications
            .AnyAsync(n =>
                n.UserId == userId &&
                n.Type == type &&
                n.CreatedAt >= dayStart &&
                n.CreatedAt < dayEnd);
    }
}