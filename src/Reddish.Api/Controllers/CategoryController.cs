using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reddish.Application.DTOs.Category;
using Reddish.Application.Services;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;


namespace Reddish.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]

public class CategoryController : ControllerBase
{
    private readonly CategoryService _categoryService;

    public CategoryController(CategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateCategoryRequest request)
    {
        var userId = GetUserId();

        var response = await _categoryService.CreateAsync(userId, request);

        return Ok(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = GetUserId();

        var categories = await _categoryService.GetAllAsync(userId);

        return Ok(categories);
    }

    private Guid GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)
              ?? User.FindFirst(JwtRegisteredClaimNames.Sub)
              ?? throw new Exception("UserId not found");

        return Guid.Parse(claim.Value);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userId = GetUserId();
        var result = await _categoryService.GetByIdAsync(userId, id);
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, CreateCategoryRequest request)
    {
        var userId = GetUserId();
        var result = await _categoryService.UpdateAsync(userId, id, request.Name);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetUserId();
        await _categoryService.DeleteAsync(userId, id);
        return NoContent();
    }
}