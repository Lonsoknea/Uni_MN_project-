using BackendProject.Models;

namespace BackendProject.Services.Interfaces;

public interface IAuditLogService
{
    Task WriteAsync(AuditLog log, CancellationToken ct);
}

