using BackendProject.Models;

namespace BackendProject.Repositories.Interfaces;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetActiveByUserIdAndHashAsync(Guid userId, string tokenHash, CancellationToken ct);
    Task AddAsync(RefreshToken token, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}

