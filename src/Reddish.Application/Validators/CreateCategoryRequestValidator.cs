using FluentValidation;
using Reddish.Application.DTOs.Category;

namespace Reddish.Application.Validators;

public class CreateCategoryRequestValidator : AbstractValidator<CreateCategoryRequest>
{
    public CreateCategoryRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Category name is required.")
            .MinimumLength(2)
            .WithMessage("Category name must be at least 2 characters long.")
            .MaximumLength(50)
            .WithMessage("Category name must not exceed 50 characters.");
    }
}