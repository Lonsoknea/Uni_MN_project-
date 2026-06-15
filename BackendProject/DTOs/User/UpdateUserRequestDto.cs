using FluentValidation;

namespace BackendProject.DTOs.User;

public sealed record UpdateUserRequestDto(string? UserName);

public class UpdateUserRequestDtoValidator : AbstractValidator<UpdateUserRequestDto>
{
    public UpdateUserRequestDtoValidator()
    {
        RuleFor(x => x.UserName)
            .MaximumLength(64)
            .When(x => x.UserName is not null);
    }
}

