using FluentValidation;
using Reddish.Application.DTOs.Settings;

namespace Reddish.Application.Validators;

public class UpdateSettingsRequestValidator
    : AbstractValidator<UpdateSettingsRequest>
{
    public UpdateSettingsRequestValidator()
    {
        RuleFor(x => x.DailyGoalMinutes)
            .GreaterThan(0)
            .WithMessage("Daily goal must be greater than 0.")
            .LessThanOrEqualTo(1440)
            .WithMessage("Daily goal cannot exceed 1440 minutes.");

        RuleFor(x => x.PreferredPomodoroMinutes)
            .InclusiveBetween(1, 180)
            .WithMessage("Pomodoro duration must be between 1 and 180 minutes.");

        RuleFor(x => x.PreferredShortBreakMinutes)
            .InclusiveBetween(1, 60)
            .WithMessage("Short break duration must be between 1 and 60 minutes.");

        RuleFor(x => x.PreferredLongBreakMinutes)
            .InclusiveBetween(1, 120)
            .WithMessage("Long break duration must be between 1 and 120 minutes.");

        RuleFor(x => x.WeeklyGoalMinutes)
                .GreaterThan(0)
                .WithMessage("Weekly goal must be greater than 0.")
                .LessThanOrEqualTo(10080)
                .WithMessage("Weekly goal cannot exceed 10080 minutes.");

        RuleFor(x => x.MonthlyGoalMinutes)
                .GreaterThan(0)
                .WithMessage("Monthly goal must be greater than 0.")
                .LessThanOrEqualTo(44640)
                .WithMessage("Monthly goal cannot exceed 44640 minutes.");
    }
}