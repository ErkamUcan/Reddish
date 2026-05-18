using Reddish.Application.DTOs.Category;
using Reddish.Application.Interfaces;
using Reddish.Domain.Entities;
using Reddish.Application.Common.Exceptions;

namespace Reddish.Application.Services;

public class CategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<CategoryResponse> CreateAsync(Guid userId, CreateCategoryRequest request)
    {
        var exists = await _categoryRepository
            .ExistsByNameAsync(userId, request.Name);

        if (exists)
            throw new ConflictException("Category already exists");

        var category = new Category
        {
            Name = request.Name,
            UserId = userId
        };

        await _categoryRepository.AddAsync(category);

        await _categoryRepository.SaveChangesAsync();

        return new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name
        };
    }

    public async Task<List<CategoryResponse>> GetAllAsync(Guid userId)
    {
        var categories = await _categoryRepository.GetByUserIdAsync(userId);

        return categories.Select(c => new CategoryResponse
        {
            Id = c.Id,
            Name = c.Name
        }).ToList();
    }

    public async Task<CategoryResponse> UpdateAsync(Guid userId, Guid categoryId, string name)
    {
        var category = await _categoryRepository.GetByIdAsync(categoryId)
                      ?? throw new NotFoundException("Category not found");

        if (category.UserId != userId)
            throw new UnauthorizedException("Forbidden");

        category.Name = name;

        await _categoryRepository.SaveChangesAsync();

        return new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name
        };
    }

    public async Task DeleteAsync(Guid userId, Guid categoryId)
    {
        var category = await _categoryRepository.GetByIdAsync(categoryId)
                      ?? throw new NotFoundException("Category not found");

        if (category.UserId != userId)
            throw new UnauthorizedException("Forbidden");

        _categoryRepository.Remove(category);
        await _categoryRepository.SaveChangesAsync();
    }

    public async Task<CategoryResponse> GetByIdAsync(Guid userId, Guid categoryId)
    {
        var category = await _categoryRepository.GetByIdAsync(categoryId)
                      ?? throw new NotFoundException("Category not found");

        if (category.UserId != userId)
            throw new UnauthorizedException("Forbidden");

        return new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name
        };
    }

}