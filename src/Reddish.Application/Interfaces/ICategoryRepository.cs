using Reddish.Domain.Entities;

namespace Reddish.Application.Interfaces;

public interface ICategoryRepository
{
    Task AddAsync(Category category);
    Task<List<Category>> GetByUserIdAsync(Guid userId);
    Task SaveChangesAsync();

    Task<Category?> GetByIdAsync(Guid id);
    void Remove(Category category);
    Task<bool> ExistsByNameAsync(Guid userId, string name);
}