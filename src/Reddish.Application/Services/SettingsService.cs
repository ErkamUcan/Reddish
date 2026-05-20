using Reddish.Application.DTOs.Settings;
using Reddish.Application.Interfaces;
using Reddish.Domain.Entities;

namespace Reddish.Application.Services;

public class SettingsService
{
    private readonly ISettingsRepository _settingsRepository;

    public SettingsService(ISettingsRepository settingsRepository)
    {
        _settingsRepository = settingsRepository;
    }

    public async Task<SettingsResponse> GetAsync(Guid userId)
    {
        var settings = await GetOrCreateSettingsAsync(userId);

        return MapToResponse(settings);
    }

    public async Task<SettingsResponse> UpdateAsync(Guid userId, UpdateSettingsRequest request)
    {
        var settings = await GetOrCreateSettingsAsync(userId);

        settings.MotivationalQuotesEnabled = request.MotivationalQuotesEnabled;
        settings.PreferredPomodoroMinutes = request.PreferredPomodoroMinutes;
        settings.PreferredShortBreakMinutes = request.PreferredShortBreakMinutes;
        settings.PreferredLongBreakMinutes = request.PreferredLongBreakMinutes;
        settings.DailyGoalMinutes = request.DailyGoalMinutes;
        settings.StreakTargetMinutes = request.StreakTargetMinutes;
        settings.WeeklyGoalMinutes = request.WeeklyGoalMinutes;
        settings.SoundEnabled = request.SoundEnabled;
        settings.MonthlyGoalMinutes = request.MonthlyGoalMinutes;

        await _settingsRepository.SaveChangesAsync();

        return MapToResponse(settings);
    }

    private async Task<UserSettings> GetOrCreateSettingsAsync(Guid userId)
    {
        var settings = await _settingsRepository.GetByUserIdAsync(userId);

        if (settings != null)
            return settings;

        settings = new UserSettings
        {
            UserId = userId
        };

        await _settingsRepository.AddAsync(settings);
        await _settingsRepository.SaveChangesAsync();

        return settings;
    }

    private static SettingsResponse MapToResponse(UserSettings settings)
    {
        return new SettingsResponse
        {
            MotivationalQuotesEnabled = settings.MotivationalQuotesEnabled,
            PreferredPomodoroMinutes = settings.PreferredPomodoroMinutes,
            PreferredShortBreakMinutes = settings.PreferredShortBreakMinutes,
            PreferredLongBreakMinutes = settings.PreferredLongBreakMinutes,
            DailyGoalMinutes = settings.DailyGoalMinutes,
            WeeklyGoalMinutes = settings.WeeklyGoalMinutes,
            SoundEnabled = settings.SoundEnabled,
            StreakTargetMinutes = settings.StreakTargetMinutes,
            MonthlyGoalMinutes = settings.MonthlyGoalMinutes,
        };
    }
}