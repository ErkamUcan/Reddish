using Reddish.Application.Common.Exceptions;
using Reddish.Application.DTOs.Auth;
using Reddish.Application.Interfaces;
using Reddish.Domain.Entities;

namespace Reddish.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHashService _hasher;
    private readonly IJwtTokenService _jwtService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHashService hasher,
        IJwtTokenService jwtService,
        IRefreshTokenRepository refreshTokenRepository)
    {
        _userRepository = userRepository;
        _hasher = hasher;
        _jwtService = jwtService;
        _refreshTokenRepository = refreshTokenRepository;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var exists = await _userRepository.ExistsByEmailAsync(request.Email);

        if (exists)
            throw new ConflictException("Email already exists");

        var user = new User
        {
            Email = request.Email,
            FullName = request.Name,
            PasswordHash = _hasher.Hash(request.Password),
            Role = "User"
        };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        var refreshToken = GenerateRefreshToken(user.Id);

        await _refreshTokenRepository.AddAsync(refreshToken);
        await _refreshTokenRepository.SaveChangesAsync();

        return new AuthResponse
        {
            Email = user.Email,
            FullName = user.FullName,
            AccessToken = _jwtService.GenerateToken(user),
            RefreshToken = refreshToken.Token
        };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);

        if (user == null)
            throw new UnauthorizedException("Invalid credentials");

        var valid = _hasher.Verify(request.Password, user.PasswordHash);

        if (!valid)
            throw new UnauthorizedException("Invalid credentials");

        var refreshToken = GenerateRefreshToken(user.Id);

        await _refreshTokenRepository.AddAsync(refreshToken);
        await _refreshTokenRepository.SaveChangesAsync();

        return new AuthResponse
        {
            Email = user.Email,
            FullName = user.FullName,
            AccessToken = _jwtService.GenerateToken(user),
            RefreshToken = refreshToken.Token
        };
    }

    public async Task<AuthResponse> RefreshAsync(RefreshTokenRequest request)
    {
        var refreshToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken);

        if (refreshToken == null)
            throw new UnauthorizedException("Invalid refresh token");

        if (!refreshToken.IsActive)
            throw new UnauthorizedException("Refresh token is expired or revoked");

        var user = refreshToken.User;

        if (user == null)
            throw new UnauthorizedException("Invalid refresh token");

        refreshToken.RevokedAtUtc = DateTime.UtcNow;

        var newRefreshToken = GenerateRefreshToken(user.Id);

        await _refreshTokenRepository.AddAsync(newRefreshToken);
        await _refreshTokenRepository.SaveChangesAsync();

        return new AuthResponse
        {
            Email = user.Email,
            FullName = user.FullName,
            AccessToken = _jwtService.GenerateToken(user),
            RefreshToken = newRefreshToken.Token
        };
    }

    private RefreshToken GenerateRefreshToken(Guid userId)
    {
        return new RefreshToken
        {
            UserId = userId,
            Token = Guid.NewGuid().ToString(),
            ExpiresAtUtc = DateTime.UtcNow.AddDays(30)
        };
    }

    public async Task LogoutAsync(LogoutRequest request)
    {
        var refreshToken = await _refreshTokenRepository
            .GetByTokenAsync(request.RefreshToken);

        if (refreshToken == null)
            throw new UnauthorizedException("Invalid refresh token");

        if (refreshToken.IsRevoked)
            throw new ConflictException("Refresh token already revoked");

        refreshToken.RevokedAtUtc = DateTime.UtcNow;

        await _refreshTokenRepository.SaveChangesAsync();
    }
}