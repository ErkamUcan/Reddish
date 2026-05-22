using FluentValidation.TestHelper;
using Reddish.Application.DTOs.Settings;
using Reddish.Application.Validators;
using Xunit;

namespace Reddish.Tests.Validators;

public class UpdateSettingsRequestValidatorTests
{
    private readonly UpdateSettingsRequestValidator _validator = new();

    [Fact]
    public void Should_Have_Error_When_DailyGoal_Is_Too_Low()
    {
        var model = CreateValidRequest();
        model.DailyGoalMinutes = -1;

        var result = _validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.DailyGoalMinutes);
    }

    [Fact]
    public void Should_Have_Error_When_DailyGoal_Is_Too_High()
    {
        var model = CreateValidRequest();
        model.DailyGoalMinutes = 5000;

        var result = _validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.DailyGoalMinutes);
    }

    [Fact]
    public void Should_Not_Have_Error_When_Request_Is_Valid()
    {
        var model = CreateValidRequest();

        var result = _validator.TestValidate(model);

        result.ShouldNotHaveAnyValidationErrors();
    }

    private static UpdateSettingsRequest CreateValidRequest()
    {
        return new UpdateSettingsRequest
        {
            MotivationalQuotesEnabled = true,
            PreferredPomodoroMinutes = 25,
            PreferredShortBreakMinutes = 5,
            PreferredLongBreakMinutes = 15,
            DailyGoalMinutes = 180,
            WeeklyGoalMinutes = 1200,
            MonthlyGoalMinutes = 5000,
            StreakTargetMinutes = 30,
            SoundEnabled = true
        };
    }
}