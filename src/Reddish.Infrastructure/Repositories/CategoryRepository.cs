using Microsoft.EntityFrameworkCore;
using Reddish.Application.Interfaces;
using Reddish.Domain.Entities;
using Reddish.Infrastructure.Persistence;

namespace Reddish.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Category category)
    {
        await _context.Categories.AddAsync(category);
    }

    public async Task<List<Category>> GetByUserIdAsync(Guid userId)
    {
        return await _context.Categories
            .Where(c => c.UserId == userId)
            .ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(Guid id)
    {
        return await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public void Remove(Category category)
    {
        _context.Categories.Remove(category);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
    public async Task<bool> ExistsByNameAsync(Guid userId, string name)
    {
        return await _context.Categories
            .AnyAsync(c =>
                c.UserId == userId &&
                c.Name.ToLower() == name.ToLower());
    }
}