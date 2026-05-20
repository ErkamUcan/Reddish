using Reddish.Domain.Entities;

namespace Reddish.Application.Interfaces;

public interface ITaskRepository
{
    Task AddAsync(TaskItem task);

    Task<List<TaskItem>> GetByUserIdAsync(Guid userId);

    Task<TaskItem?> GetByIdAsync(Guid id);

    void Remove(TaskItem task);

    Task SaveChangesAsync();
}