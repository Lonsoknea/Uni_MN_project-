using BackendProject.DTOs.Role;
using BackendProject.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BackendProject.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    // Example admin endpoint requiring a permission.
    // Ensure permissions are seeded in DatabaseSeeders.
    [HttpPost("permissions/assign")]
    public async Task<IActionResult> AssignPermission([FromBody] AssignPermissionRequestDto dto, CancellationToken ct)
    {
        await _adminService.AssignPermissionToRoleAsync(dto, ct);
        return NoContent();
    }
}

