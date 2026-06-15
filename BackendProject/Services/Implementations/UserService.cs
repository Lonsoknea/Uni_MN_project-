using System.Security.Claims;
using AutoMapper;
using BackendProject.DTOs.User;
using BackendProject.Models;
using BackendProject.Repositories.Interfaces;
using BackendProject.Services.Interfaces;
using BCrypt.Net;

namespace BackendProject.Services.Implementations;

public class UserService : IUserService
{
    private readonly IUserRepository _users;
    private readonly IHttpContextAccessor _http;

    public UserService(IUserRepository users, IHttpContextAccessor http)
    {
        _users = users;
        _http = http;
    }

    public async Task<UserDto> GetMeAsync(CancellationToken ct)
    {
        var userId = GetUserId();
        var user = await _users.GetByIdAsync(userId, ct);
        if (user is null) throw new UnauthorizedAccessException();

        var roles = user.UserRoles.Select(x => x.Role.Name).ToArray();
        return new UserDto(user.Id, user.Email, user.UserName, roles);
    }

    public async Task<UserDto> UpdateMeAsync(UpdateUserRequestDto dto, CancellationToken ct)
    {
        var userId = GetUserId();
        var user = await _users.GetByIdAsync(userId, ct);
        if (user is null) throw new UnauthorizedAccessException();

        if (dto.UserName is not null)
            user.UserName = dto.UserName;

        await _users.SaveChangesAsync(ct);

        var roles = user.UserRoles.Select(x => x.Role.Name).ToArray();
        return new UserDto(user.Id, user.Email, user.UserName, roles);
    }

    private Guid GetUserId()
    {
        var sub = _http.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier)
                  ?? _http.HttpContext?.User.FindFirstValue("sub");

        if (sub is null) throw new UnauthorizedAccessException();
        return Guid.Parse(sub);
    }
}

