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
        var model = new UpdateSettingsRequest
        {
            DailyGoalMinutes = -1
        };

        var result = _validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.DailyGoalMinutes);
    }

    [Fact]
    public void Should_Have_Error_When_DailyGoal_Is_Too_High()
    {
        var model = new UpdateSettingsRequest
        {
            DailyGoalMinutes = 5000
        };

        var result = _validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.DailyGoalMinutes);
    }

    [Fact]
    public void Should_Not_Have_Error_When_Request_Is_Valid()
    {
        var model = new UpdateSettingsRequest
        {
            DailyGoalMinutes = 180
        };

        var result = _validator.TestValidate(model);

        result.ShouldNotHaveAnyValidationErrors();
    }
}