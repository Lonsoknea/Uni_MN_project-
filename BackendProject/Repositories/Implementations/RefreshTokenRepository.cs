using BackendProject.Data;
using BackendProject.Models;
using BackendProject.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BackendProject.Repositories.Implementations;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly ApplicationDbContext _db;

    public RefreshTokenRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<RefreshToken?> GetActiveByUserIdAndHashAsync(Guid userId, string tokenHash, CancellationToken ct)
    {
        return await _db.RefreshTokens
            .FirstOrDefaultAsync(x => x.UserId == userId && x.TokenHash == tokenHash && !x.IsRevoked, ct);
    }

    public async Task AddAsync(RefreshToken token, CancellationToken ct)
    {
        await _db.RefreshTokens.AddAsync(token, ct);
    }

    public Task SaveChangesAsync(CancellationToken ct) => _db.SaveChangesAsync(ct);
}

