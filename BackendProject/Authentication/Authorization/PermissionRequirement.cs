using Microsoft.AspNetCore.Authorization;

namespace BackendProject.Authentication.Authorization;

public class PermissionRequirement : IAuthorizationRequirement
{
    // Generic requirement; actual permission is read from route/endpoint metadata by controller usage.
    // Production systems commonly implement named requirements for each permission.
}

