using BackendProject.DTOs.Auth;

namespace BackendProject.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginRequestDto dto, CancellationToken ct);
    Task<AuthResponseDto> RefreshAsync(RefreshRequestDto dto, CancellationToken ct);
    Task LogoutAsync(LogoutRequestDto dto, CancellationToken ct);
}

