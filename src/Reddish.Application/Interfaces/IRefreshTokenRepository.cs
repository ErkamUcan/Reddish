using Reddish.Domain.Entities;

namespace Reddish.Application.Interfaces;

public interface IRefreshTokenRepository
{
    Task AddAsync(RefreshToken refreshToken);

    Task<RefreshToken?> GetByTokenAsync(string token);

    Task SaveChangesAsync();
}