using Moq;
using Reddish.Application.Interfaces;
using Reddish.Application.Services;
using Reddish.Domain.Entities;
using Xunit;

namespace Reddish.Tests.Services;

public class StatisticsServiceTests
{
    private readonly Mock<IStudySessionRepository> _studySessionRepositoryMock = new();
    private readonly StatisticsService _service;

    public StatisticsServiceTests()
    {
        _service = new StatisticsService(_studySessionRepositoryMock.Object);
    }

    [Fact]
    public async Task GetCategoryBreakdownAsync_Should_Group_Sessions_By_Category()
    {
        var userId = Guid.NewGuid();

        var category = new Category
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = "Math"
        };

        var sessions = new List<StudySession>
        {
            new()
            {
                UserId = userId,
                Category = category,
                DurationInMinutes = 60
            },
            new()
            {
                UserId = userId,
                Category = category,
                DurationInMinutes = 40
            }
        };

        _studySessionRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(sessions);

        var result = await _service.GetCategoryBreakdownAsync(userId);

        Assert.Single(result);
        Assert.Equal("Math", result[0].CategoryName);
        Assert.Equal(100, result[0].TotalMinutes);
        Assert.Equal(2, result[0].SessionCount);
    }

    [Fact]
    public async Task GetHeatmapAsync_Should_Return_Intensity_Based_On_TotalMinutes()
    {
        var userId = Guid.NewGuid();
        var today = DateTime.UtcNow.Date;

        var sessions = new List<StudySession>
        {
            new()
            {
                UserId = userId,
                StartedAtUtc = today,
                DurationInMinutes = 150
            }
        };

        _studySessionRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(sessions);

        var result = await _service.GetHeatmapAsync(userId, today.Year);

        Assert.Single(result);
        Assert.Equal(150, result[0].TotalMinutes);
        Assert.Equal(4, result[0].Intensity);
    }
}