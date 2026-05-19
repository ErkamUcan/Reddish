using FluentValidation;
using Reddish.Application.DTOs.StudySession;

namespace Reddish.Application.Validators;

public class StartStudySessionRequestValidator
    : AbstractValidator<StartStudySessionRequest>
{
    public StartStudySessionRequestValidator()
    {
        RuleFor(x => x.CategoryId)
            .NotEmpty()
            .WithMessage("Category is required.");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MaximumLength(100)
            .WithMessage("Title must not exceed 100 characters.");

        RuleFor(x => x.Notes)
            .MaximumLength(1000)
            .WithMessage("Notes must not exceed 1000 characters.");
    }
}