using BackendProject.Models;

namespace BackendProject.Repositories.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct);
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<User> AddAsync(User user, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}

