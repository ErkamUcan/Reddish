using FluentValidation.TestHelper;
using Reddish.Application.DTOs.StudySession;
using Reddish.Application.Validators;
using Reddish.Domain.Enums;
using Xunit;

namespace Reddish.Tests.Validators;

public class CreateStudySessionRequestValidatorTests
{
    private readonly CreateStudySessionRequestValidator _validator = new();

    [Fact]
    public void Should_Have_Error_When_EndDate_Is_Before_StartDate()
    {
        var model = new CreateStudySessionRequest
        {
            CategoryId = Guid.NewGuid(),
            Title = "Manual session",
            Mode = SessionMode.Stopwatch,
            StartedAtUtc = DateTime.UtcNow,
            EndedAtUtc = DateTime.UtcNow.AddMinutes(-10)
        };

        var result = _validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.EndedAtUtc);
    }

    [Fact]
    public void Should_Have_Error_When_Session_Is_Longer_Than_12_Hours()
    {
        var model = new CreateStudySessionRequest
        {
            CategoryId = Guid.NewGuid(),
            Title = "Too long session",
            Mode = SessionMode.Stopwatch,
            StartedAtUtc = DateTime.UtcNow.AddHours(-13),
            EndedAtUtc = DateTime.UtcNow
        };

        var result = _validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x);
    }

    [Fact]
    public void Should_Have_Error_When_PlannedDuration_Is_Too_Long()
    {
        var model = new CreateStudySessionRequest
        {
            CategoryId = Guid.NewGuid(),
            Title = "Pomodoro",
            Mode = SessionMode.Pomodoro,
            StartedAtUtc = DateTime.UtcNow.AddMinutes(-30),
            EndedAtUtc = DateTime.UtcNow,
            PlannedDurationMinutes = 1000
        };

        var result = _validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.PlannedDurationMinutes);
    }

    [Fact]
    public void Should_Not_Have_Error_When_Request_Is_Valid()
    {
        var model = new CreateStudySessionRequest
        {
            CategoryId = Guid.NewGuid(),
            Title = "Manual study",
            Mode = SessionMode.Stopwatch,
            StartedAtUtc = DateTime.UtcNow.AddMinutes(-45),
            EndedAtUtc = DateTime.UtcNow,
            PlannedDurationMinutes = 45
        };

        var result = _validator.TestValidate(model);

        result.ShouldNotHaveAnyValidationErrors();
    }
}