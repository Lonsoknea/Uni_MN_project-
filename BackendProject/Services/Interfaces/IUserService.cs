using BackendProject.DTOs.User;

namespace BackendProject.Services.Interfaces;

public interface IUserService
{
    Task<UserDto> GetMeAsync(CancellationToken ct);
    Task<UserDto> UpdateMeAsync(UpdateUserRequestDto dto, CancellationToken ct);
}

