using BackendProject.DTOs.Role;

namespace BackendProject.Services.Interfaces;

public interface IAdminService
{
    Task AssignPermissionToRoleAsync(AssignPermissionRequestDto dto, CancellationToken ct);
}

