using BackendProject.DTOs.Role;

namespace BackendProject.Services.Interfaces;

public interface IRoleService
{
    Task<IReadOnlyList<RoleDto>> GetAllAsync(CancellationToken ct);
    Task<RoleDto> CreateAsync(CreateRoleRequestDto dto, CancellationToken ct);
}

