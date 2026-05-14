using Reddish.Domain.Entities;

namespace Reddish.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}