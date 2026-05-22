using FluentValidation.TestHelper;
using Reddish.Application.DTOs.StudySession;
using Reddish.Application.Validators;
using Reddish.Domain.Enums;
using Xunit;

namespace Reddish.Tests.Validators;

public class StartStudySessionRequestValidatorTests
{
    private readonly StartStudySessionRequestValidator _validator = new();

    [Fact]
    public void Should_Have_Error_When_CategoryId_Is_Empty()
    {
        var model = new StartStudySessionRequest
        {
            CategoryId = Guid.Empty,
            Title = "Study session",
            Mode = SessionMode.Stopwatch
        };

        var result = _validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.CategoryId);
    }

    [Fact]
    public void Should_Have_Error_When_Title_Is_Whitespace()
    {
        var model = new StartStudySessionRequest
        {
            CategoryId = Guid.NewGuid(),
            Title = "   ",
            Mode = SessionMode.Stopwatch
        };

        var result = _validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Should_Have_Error_When_PlannedDuration_Is_Zero()
    {
        var model = new StartStudySessionRequest
        {
            CategoryId = Guid.NewGuid(),
            Title = "Pomodoro",
            Mode = SessionMode.Pomodoro,
            PlannedDurationMinutes = 0
        };

        var result = _validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.PlannedDurationMinutes);
    }

    [Fact]
    public void Should_Not_Have_Error_When_Request_Is_Valid()
    {
        var model = new StartStudySessionRequest
        {
            CategoryId = Guid.NewGuid(),
            Title = "Pomodoro study",
            Mode = SessionMode.Pomodoro,
            PlannedDurationMinutes = 25,
            Notes = "Focus session"
        };

        var result = _validator.TestValidate(model);

        result.ShouldNotHaveAnyValidationErrors();
    }
}