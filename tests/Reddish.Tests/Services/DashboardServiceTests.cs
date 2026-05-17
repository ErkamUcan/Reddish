using Moq;
using Reddish.Application.Interfaces;
using Reddish.Application.Services;
using Reddish.Domain.Entities;

namespace Reddish.Tests.Services;

public class DashboardServiceTests
{
    [Fact]
    public async Task GetSummary_ShouldCalculateTodayFocusMinutesCorrectly()
    {
        // Arrange

        var studySessionRepositoryMock =
            new Mock<IStudySessionRepository>();

        var settingsRepositoryMock =
            new Mock<ISettingsRepository>();

        var userId = Guid.NewGuid();

        var sessions = new List<StudySession>
        {
            new()
            {
                DurationInMinutes = 30,
                StartedAtUtc = DateTime.UtcNow
            },

            new()
            {
                DurationInMinutes = 45,
                StartedAtUtc = DateTime.UtcNow
            },

            new()
            {
                DurationInMinutes = 120,
                StartedAtUtc = DateTime.UtcNow.AddDays(-1)
            }
        };

        studySessionRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(sessions);

        settingsRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(new UserSettings
            {
                DailyGoalMinutes = 120
            });

        var dashboardService = new DashboardService(
            studySessionRepositoryMock.Object,
            settingsRepositoryMock.Object
        );

        // Act

        var result = await dashboardService.GetSummaryAsync(userId);

        // Assert

        Assert.Equal(75, result.TodayFocusMinutes);
    }

    
}