using BackendProject.DTOs.Role;
using BackendProject.Repositories.Interfaces;
using BackendProject.Services.Interfaces;

namespace BackendProject.Services.Implementations;

public class AdminService : IAdminService
{
    public AdminService() { }

    public async Task AssignPermissionToRoleAsync(AssignPermissionRequestDto dto, CancellationToken ct)
    {
        // This requires Permission entity repo and junction table persistence.
        // Implement in next iteration.
        await Task.CompletedTask;
        throw new NotImplementedException("AssignPermissionToRoleAsync not implemented yet.");
    }
}

