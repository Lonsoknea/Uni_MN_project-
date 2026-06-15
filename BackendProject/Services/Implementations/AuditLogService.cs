using BackendProject.Models;
using BackendProject.Repositories.Interfaces;
using BackendProject.Services.Interfaces;

namespace BackendProject.Services.Implementations;

public class AuditLogService : IAuditLogService
{
    private readonly IAuditLogRepository _repo;

    public AuditLogService(IAuditLogRepository repo)
    {
        _repo = repo;
    }

    public async Task WriteAsync(AuditLog log, CancellationToken ct)
    {
        await _repo.AddAsync(log, ct);
        await _repo.SaveChangesAsync(ct);
    }
}

