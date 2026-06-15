using BackendProject.Data;
using BackendProject.Models;
using BackendProject.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BackendProject.Repositories.Implementations;

public class RoleRepository : IRoleRepository
{
    private readonly ApplicationDbContext _db;

    public RoleRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Role>> GetAllAsync(CancellationToken ct)
    {
        return await _db.Roles.OrderBy(x => x.Name).ToListAsync(ct);
    }

    public async Task<Role?> GetByNameAsync(string name, CancellationToken ct)
    {
        return await _db.Roles.FirstOrDefaultAsync(x => x.Name == name, ct);
    }

    public async Task<Role> AddAsync(Role role, CancellationToken ct)
    {
        await _db.Roles.AddAsync(role, ct);
        return role;
    }

    public Task SaveChangesAsync(CancellationToken ct) => _db.SaveChangesAsync(ct);
}

