using Moq;
using Reddish.Application.Common.Exceptions;
using Reddish.Application.DTOs.Auth;
using Reddish.Application.Interfaces;
using Reddish.Application.Services;
using Reddish.Domain.Entities;

namespace Reddish.Tests.Services;

public class AuthServiceTests
{
    [Fact]
    public async Task Login_WrongPassword_ShouldThrowUnauthorizedException()
    {
        // Arrange

        var userRepositoryMock = new Mock<IUserRepository>();

        var passwordHasherMock = new Mock<IPasswordHashService>();

        var jwtServiceMock = new Mock<IJwtTokenService>();

        var refreshTokenRepositoryMock = new Mock<IRefreshTokenRepository>();

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@test.com",
            PasswordHash = "hashed-password",
            FullName = "Erkam Uçan",
            Role = "User"
        };

        userRepositoryMock
            .Setup(x => x.GetByEmailAsync(user.Email))
            .ReturnsAsync(user);

        passwordHasherMock
            .Setup(x => x.Verify("wrong-password", user.PasswordHash))
            .Returns(false);

        var authService = new AuthService(
            userRepositoryMock.Object,
            passwordHasherMock.Object,
            jwtServiceMock.Object,
            refreshTokenRepositoryMock.Object
        );

        var request = new LoginRequest
        {
            Email = user.Email,
            Password = "wrong-password"
        };

        // Act + Assert

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            authService.LoginAsync(request));
    }

    [Fact]
    public async Task Login_ValidCredentials_ShouldReturnAuthResponse()
    {
        // Arrange
        var userRepositoryMock = new Mock<IUserRepository>();
        var passwordHasherMock = new Mock<IPasswordHashService>();
        var jwtServiceMock = new Mock<IJwtTokenService>();
        var refreshTokenRepositoryMock = new Mock<IRefreshTokenRepository>();

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@test.com",
            PasswordHash = "hashed-password",
            FullName = "Erkam Uçan",
            Role = "User"
        };

        userRepositoryMock
            .Setup(x => x.GetByEmailAsync(user.Email))
            .ReturnsAsync(user);

        passwordHasherMock
            .Setup(x => x.Verify("123456", user.PasswordHash))
            .Returns(true);

        jwtServiceMock
            .Setup(x => x.GenerateToken(user))
            .Returns("fake-access-token");

        var authService = new AuthService(
            userRepositoryMock.Object,
            passwordHasherMock.Object,
            jwtServiceMock.Object,
            refreshTokenRepositoryMock.Object
        );

        var request = new LoginRequest
        {
            Email = user.Email,
            Password = "123456"
        };

        // Act
        var result = await authService.LoginAsync(request);

        // Assert
        Assert.Equal(user.Email, result.Email);
        Assert.Equal(user.FullName, result.FullName);
        Assert.Equal("fake-access-token", result.AccessToken);
        Assert.False(string.IsNullOrWhiteSpace(result.RefreshToken));

        refreshTokenRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<RefreshToken>()),
            Times.Once
        );

        refreshTokenRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once
        );
    }

    [Fact]
    public async Task Refresh_ShouldRevokeOldToken_AndReturnNewTokens()
    {
        // Arrange

        var userRepositoryMock = new Mock<IUserRepository>();

        var passwordHasherMock = new Mock<IPasswordHashService>();

        var jwtServiceMock = new Mock<IJwtTokenService>();

        var refreshTokenRepositoryMock =
            new Mock<IRefreshTokenRepository>();

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@test.com",
            FullName = "Erkam Uçan",
            Role = "User"
        };

        var existingRefreshToken = new RefreshToken
        {
            UserId = user.Id,
            Token = "old-refresh-token",
            ExpiresAtUtc = DateTime.UtcNow.AddDays(7),
            User = user
        };

        refreshTokenRepositoryMock
            .Setup(x => x.GetByTokenAsync("old-refresh-token"))
            .ReturnsAsync(existingRefreshToken);

        jwtServiceMock
            .Setup(x => x.GenerateToken(user))
            .Returns("new-access-token");

        var authService = new AuthService(
            userRepositoryMock.Object,
            passwordHasherMock.Object,
            jwtServiceMock.Object,
            refreshTokenRepositoryMock.Object
        );

        var request = new RefreshTokenRequest
        {
            RefreshToken = "old-refresh-token"
        };

        // Act

        var result = await authService.RefreshAsync(request);

        // Assert

        Assert.Equal("new-access-token", result.AccessToken);

        Assert.NotNull(result.RefreshToken);

        Assert.NotEqual(
            "old-refresh-token",
            result.RefreshToken
        );

        Assert.NotNull(existingRefreshToken.RevokedAtUtc);

        refreshTokenRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<RefreshToken>()),
            Times.Once
        );

        refreshTokenRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once
        );
    }



}