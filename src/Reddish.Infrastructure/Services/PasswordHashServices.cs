using Reddish.Application.Interfaces;

namespace Reddish.Infrastructure.Services;

public class PasswordHashService : IPasswordHashService
{
    public string Hash(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool Verify(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }
}