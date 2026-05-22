using FluentValidation.TestHelper;
using Reddish.Application.DTOs.Tasks;
using Reddish.Application.Validators;
using Reddish.Domain.Enums;
using Xunit;

namespace Reddish.Tests.Validators;

public class CreateTaskRequestValidatorTests
{
    private readonly CreateTaskRequestValidator _validator = new();

    [Fact]
    public void Should_Have_Error_When_Title_Is_Empty()
    {
        var model = new CreateTaskRequest
        {
            Title = "",
            Priority = TaskPriority.Medium
        };

        var result = _validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Should_Have_Error_When_Title_Is_Whitespace()
    {
        var model = new CreateTaskRequest
        {
            Title = "   ",
            Priority = TaskPriority.Medium
        };

        var result = _validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Should_Have_Error_When_EstimatedMinutes_Is_Zero()
    {
        var model = new CreateTaskRequest
        {
            Title = "Study math",
            Priority = TaskPriority.Medium,
            EstimatedMinutes = 0
        };

        var result = _validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.EstimatedMinutes);
    }

    [Fact]
    public void Should_Not_Have_Error_When_Request_Is_Valid()
    {
        var model = new CreateTaskRequest
        {
            Title = "Study math",
            Description = "Chapter 1",
            Priority = TaskPriority.Medium,
            EstimatedMinutes = 45
        };

        var result = _validator.TestValidate(model);

        result.ShouldNotHaveAnyValidationErrors();
    }
}