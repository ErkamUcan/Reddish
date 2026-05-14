using Reddish.Application.DTOs.Auth;
using Reddish.Application.Interfaces;
using Reddish.Domain.Entities;
using Reddish.Application.Common.Exceptions;

namespace Reddish.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHashService _hasher;
    private readonly IJwtTokenService _jwtService;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHashService hasher,
        IJwtTokenService jwtService)
    {
        _userRepository = userRepository;
        _hasher = hasher;
        _jwtService = jwtService;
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

        return new AuthResponse
        {
            Email = user.Email,
            FullName = user.FullName,
            Token = _jwtService.GenerateToken(user)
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

        return new AuthResponse
        {
            Email = user.Email,
            FullName = user.FullName,
            Token = _jwtService.GenerateToken(user)
        };
    }

}