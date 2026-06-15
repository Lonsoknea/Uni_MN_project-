using BackendProject.Models;

namespace BackendProject.Repositories.Interfaces;

public interface IRoleRepository
{
    Task<IReadOnlyList<Role>> GetAllAsync(CancellationToken ct);
    Task<Role?> GetByNameAsync(string name, CancellationToken ct);
    Task<Role> AddAsync(Role role, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}

