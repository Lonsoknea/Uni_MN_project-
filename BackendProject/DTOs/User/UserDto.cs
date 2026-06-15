namespace BackendProject.DTOs.User;

public sealed record UserDto(
    Guid Id,
    string Email,
    string UserName,
    IReadOnlyList<string> Roles
);

