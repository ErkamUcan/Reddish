using FluentValidation;
using Reddish.Application.DTOs.StudySession;

namespace Reddish.Application.Validators;

public class CreateStudySessionRequestValidator
    : AbstractValidator<CreateStudySessionRequest>
{
    public CreateStudySessionRequestValidator()
    {
        RuleFor(x => x.CategoryId)
            .NotEmpty()
            .WithMessage("Category is required.");

        RuleFor(x => x.Notes)
            .MaximumLength(1000)
            .WithMessage("Notes must not exceed 1000 characters.");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MaximumLength(100)
            .WithMessage("Title must not exceed 100 characters.");

        RuleFor(x => x.StartedAtUtc)
            .LessThanOrEqualTo(DateTime.UtcNow)
            .WithMessage("Start date cannot be in the future.");

        RuleFor(x => x.EndedAtUtc)
            .GreaterThan(x => x.StartedAtUtc)
            .WithMessage("End date must be after start date.");

        RuleFor(x => x)
            .Must(x => (x.EndedAtUtc - x.StartedAtUtc).TotalMinutes <= 720)
            .WithMessage("Study session cannot be longer than 12 hours.");
    }
}