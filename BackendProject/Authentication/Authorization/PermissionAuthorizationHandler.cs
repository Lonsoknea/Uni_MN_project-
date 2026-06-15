using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace BackendProject.Authentication.Authorization;

public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        // For a minimal production-ready skeleton, validate that caller has at least one permission claim.
        // In real usage you'd map required permission(s) via endpoint metadata.
        var permissions = context.User.FindAll("permission").Select(c => c.Value).ToHashSet();
        if (permissions.Count > 0)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

