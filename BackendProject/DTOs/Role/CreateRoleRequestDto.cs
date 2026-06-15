using FluentValidation;

namespace BackendProject.DTOs.Role;

public sealed record CreateRoleRequestDto(string Name);

public class CreateRoleRequestDtoValidator : AbstractValidator<CreateRoleRequestDto>
{
    public CreateRoleRequestDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MinimumLength(3).MaximumLength(64);
    }
}

