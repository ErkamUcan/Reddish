using Moq;
using Reddish.Application.Interfaces;
using Reddish.Application.Services;
using Reddish.Domain.Entities;
using Xunit;

namespace Reddish.Tests.Services;

public class ReportsServiceTests
{
    private readonly Mock<IStudySessionRepository> _studySessionRepositoryMock = new();
    private readonly Mock<ISettingsRepository> _settingsRepositoryMock = new();
    private readonly ReportsService _service;

    public ReportsServiceTests()
    {
        _service = new ReportsService(
            _studySessionRepositoryMock.Object,
            _settingsRepositoryMock.Object);
    }

    [Fact]
    public async Task GetWeeklyReportAsync_Should_Calculate_TotalMinutes_And_SessionCount()
    {
        var userId = Guid.NewGuid();

        var sessions = new List<StudySession>
        {
            new()
            {
                UserId = userId,
                Title = "Session 1",
                StartedAtUtc = DateTime.UtcNow.AddDays(-1),
                DurationInMinutes = 60
            },
            new()
            {
                UserId = userId,
                Title = "Session 2",
                StartedAtUtc = DateTime.UtcNow,
                DurationInMinutes = 90
            }
        };

        _studySessionRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(sessions);

        _settingsRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync((UserSettings?)null);

        var result = await _service.GetWeeklyReportAsync(userId);

        Assert.Equal(150, result.TotalMinutes);
        Assert.Equal(2, result.SessionCount);
    }

    [Fact]
    public async Task GetMonthlyReportAsync_Should_Calculate_TotalMinutes_And_SessionCount()
    {
        var userId = Guid.NewGuid();

        var sessions = new List<StudySession>
        {
            new()
            {
                UserId = userId,
                Title = "Session 1",
                StartedAtUtc = DateTime.UtcNow.AddDays(-3),
                DurationInMinutes = 120
            },
            new()
            {
                UserId = userId,
                Title = "Session 2",
                StartedAtUtc = DateTime.UtcNow,
                DurationInMinutes = 30
            }
        };

        _studySessionRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(sessions);

        _settingsRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync((UserSettings?)null);

        var result = await _service.GetMonthlyReportAsync(userId);

        Assert.Equal(150, result.TotalMinutes);
        Assert.Equal(2, result.SessionCount);
    }
}