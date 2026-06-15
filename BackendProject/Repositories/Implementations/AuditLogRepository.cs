using BackendProject.Data;
using BackendProject.Models;
using BackendProject.Repositories.Interfaces;

namespace BackendProject.Repositories.Implementations;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly ApplicationDbContext _db;

    public AuditLogRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(AuditLog log, CancellationToken ct)
    {
        await _db.AuditLogs.AddAsync(log, ct);
    }

    public Task SaveChangesAsync(CancellationToken ct) => _db.SaveChangesAsync(ct);
}

