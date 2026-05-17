using Reddish.Domain.Entities;

namespace Reddish.Application.Interfaces;

public interface ISettingsRepository
{
    Task<UserSettings?> GetByUserIdAsync(Guid userId);

    Task AddAsync(UserSettings settings);

    Task SaveChangesAsync();
}