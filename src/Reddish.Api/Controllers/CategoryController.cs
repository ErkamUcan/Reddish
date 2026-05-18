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
    [EndpointSummary("Create category")]
    [EndpointDescription("Creates a new study category for the authenticated user.")]
    [ProducesResponseType(typeof(CategoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateCategoryRequest request)
    {
        var userId = GetUserId();

        var response = await _categoryService.CreateAsync(userId, request);

        return Ok(response);
    }

    [HttpGet]
    [EndpointSummary("Get categories")]
    [EndpointDescription("Returns all study categories belonging to the authenticated user.")]
    [ProducesResponseType(typeof(List<CategoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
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
    [EndpointSummary("Get category by id")]
    [EndpointDescription("Returns a single category if it belongs to the authenticated user.")]
    [ProducesResponseType(typeof(CategoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userId = GetUserId();
        var result = await _categoryService.GetByIdAsync(userId, id);
        return Ok(result);
    }

    [HttpPut("{id}")]
    [EndpointSummary("Update category")]
    [EndpointDescription("Updates the selected category if it belongs to the authenticated user.")]
    [ProducesResponseType(typeof(CategoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(Guid id, CreateCategoryRequest request)
    {
        var userId = GetUserId();
        var result = await _categoryService.UpdateAsync(userId, id, request.Name);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [EndpointSummary("Delete category")]
    [EndpointDescription("Deletes the selected category if it belongs to the authenticated user.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetUserId();
        await _categoryService.DeleteAsync(userId, id);
        return NoContent();
    }
}