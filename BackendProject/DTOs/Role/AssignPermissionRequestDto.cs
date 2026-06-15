using FluentValidation;

namespace BackendProject.DTOs.Role;

public sealed record AssignPermissionRequestDto(Guid RoleId, string PermissionName);

public class AssignPermissionRequestDtoValidator : AbstractValidator<AssignPermissionRequestDto>
{
    public AssignPermissionRequestDtoValidator()
    {
        RuleFor(x => x.RoleId).NotEmpty();
        RuleFor(x => x.PermissionName).NotEmpty().MinimumLength(3).MaximumLength(128);
    }
}

