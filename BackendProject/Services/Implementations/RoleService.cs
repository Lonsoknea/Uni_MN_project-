using AutoMapper;
using BackendProject.DTOs.Role;
using BackendProject.Models;
using BackendProject.Repositories.Interfaces;
using BackendProject.Services.Interfaces;

namespace BackendProject.Services.Implementations;

public class RoleService : IRoleService
{
    private readonly IRoleRepository _roles;

    public RoleService(IRoleRepository roles)
    {
        _roles = roles;
    }

    public async Task<IReadOnlyList<RoleDto>> GetAllAsync(CancellationToken ct)
    {
        var roles = await _roles.GetAllAsync(ct);
        return roles.Select(r => new RoleDto(r.Id, r.Name)).ToList();
    }

    public async Task<RoleDto> CreateAsync(CreateRoleRequestDto dto, CancellationToken ct)
    {
        var existing = await _roles.GetByNameAsync(dto.Name, ct);
        if (existing is not null) return new RoleDto(existing.Id, existing.Name);

        var role = new Role { Id = Guid.NewGuid(), Name = dto.Name };
        await _roles.AddAsync(role, ct);
        await _roles.SaveChangesAsync(ct);

        return new RoleDto(role.Id, role.Name);
    }
}

