using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reddish.Application.Common.Responses;
using Reddish.Application.DTOs.Category;
using Reddish.Application.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Asp.Versioning;

namespace Reddish.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class CategoryController : BaseApiController
{
    private readonly CategoryService _categoryService;

    public CategoryController(CategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpPost]
    [EndpointSummary("Create category")]
    [EndpointDescription("Creates a new study category for the authenticated user.")]
    [ProducesResponseType(typeof(ApiResponse<CategoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateCategoryRequest request)
    {
        var userId = UserId;

        var response = await _categoryService.CreateAsync(userId, request);

        return Ok(ApiResponse<CategoryResponse>.Ok(
            response,
            "Category created successfully"
        ));
    }

    [HttpGet]
    [EndpointSummary("Get categories")]
    [EndpointDescription("Returns all study categories belonging to the authenticated user.")]
    [ProducesResponseType(typeof(ApiResponse<List<CategoryResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll()
    {
        var userId = UserId;

        var categories = await _categoryService.GetAllAsync(userId);

        return Ok(ApiResponse<List<CategoryResponse>>.Ok(
            categories,
            "Categories retrieved successfully"
        ));
    }

    [HttpGet("{id}")]
    [EndpointSummary("Get category by id")]
    [EndpointDescription("Returns a single category if it belongs to the authenticated user.")]
    [ProducesResponseType(typeof(ApiResponse<CategoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userId = UserId;

        var result = await _categoryService.GetByIdAsync(userId, id);

        return Ok(ApiResponse<CategoryResponse>.Ok(
            result,
            "Category retrieved successfully"
        ));
    }

    [HttpPut("{id}")]
    [EndpointSummary("Update category")]
    [EndpointDescription("Updates the selected category if it belongs to the authenticated user.")]
    [ProducesResponseType(typeof(ApiResponse<CategoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(Guid id, CreateCategoryRequest request)
    {
        var userId = UserId;

        var result = await _categoryService.UpdateAsync(userId, id, request.Name);

        return Ok(ApiResponse<CategoryResponse>.Ok(
            result,
            "Category updated successfully"
        ));
    }

    [HttpDelete("{id}")]
    [EndpointSummary("Delete category")]
    [EndpointDescription("Deletes the selected category if it belongs to the authenticated user.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = UserId;

        await _categoryService.DeleteAsync(userId, id);

        return NoContent();
    }

}