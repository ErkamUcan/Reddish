using FluentValidation;
using Reddish.Application.DTOs.Tasks;
using Reddish.Domain.Enums;

namespace Reddish.Application.Validators;

public class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
{
    public CreateTaskRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Task title is required.")
            .MaximumLength(150)
            .WithMessage("Task title must not exceed 150 characters.")
            .Must(title => !string.IsNullOrWhiteSpace(title))
            .WithMessage("Task title cannot be empty or whitespace.");

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .WithMessage("Task description must not exceed 1000 characters.");

        RuleFor(x => x.Priority)
            .Must(priority => System.Enum.IsDefined(typeof(TaskPriority), priority))
            .WithMessage("Invalid task priority.");

        RuleFor(x => x.EstimatedMinutes)
            .GreaterThan(0)
            .When(x => x.EstimatedMinutes.HasValue)
            .WithMessage("Estimated minutes must be greater than 0.")
            .LessThanOrEqualTo(1440)
            .When(x => x.EstimatedMinutes.HasValue)
            .WithMessage("Estimated minutes cannot exceed 1440 minutes.");
    }
}