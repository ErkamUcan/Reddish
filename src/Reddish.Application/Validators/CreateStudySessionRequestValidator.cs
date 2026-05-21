using FluentValidation;
using Reddish.Application.DTOs.StudySession;
using Reddish.Domain.Enums;

namespace Reddish.Application.Validators;

public class CreateStudySessionRequestValidator
    : AbstractValidator<CreateStudySessionRequest>
{
    public CreateStudySessionRequestValidator()
    {
        RuleFor(x => x.CategoryId)
            .NotEmpty()
            .WithMessage("Category is required.");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MaximumLength(100)
            .WithMessage("Title must not exceed 100 characters.")
            .Must(title => !string.IsNullOrWhiteSpace(title))
            .WithMessage("Title cannot be empty or whitespace.");

        RuleFor(x => x.Mode)
            .Must(mode => System.Enum.IsDefined(typeof(SessionMode), mode))
            .WithMessage("Invalid session mode.");

        RuleFor(x => x.StartedAtUtc)
            .LessThanOrEqualTo(DateTime.UtcNow)
            .WithMessage("Start date cannot be in the future.");

        RuleFor(x => x.EndedAtUtc)
            .GreaterThan(x => x.StartedAtUtc)
            .WithMessage("End date must be after start date.");

        RuleFor(x => x)
            .Must(x => (x.EndedAtUtc - x.StartedAtUtc).TotalMinutes <= 720)
            .WithMessage("Study session cannot be longer than 12 hours.");

        RuleFor(x => x.Notes)
            .MaximumLength(1000)
            .WithMessage("Notes must not exceed 1000 characters.");

        RuleFor(x => x.PlannedDurationMinutes)
            .GreaterThan(0)
            .When(x => x.PlannedDurationMinutes.HasValue)
            .WithMessage("Planned duration must be greater than 0.")
            .LessThanOrEqualTo(720)
            .When(x => x.PlannedDurationMinutes.HasValue)
            .WithMessage("Planned duration cannot exceed 720 minutes.");
    }
}