using BackendProject.DTOs.User;
using BackendProject.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BackendProject.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> GetMe(CancellationToken ct)
    {
        var dto = await _userService.GetMeAsync(ct);
        return Ok(dto);
    }

    [HttpPut("me")]
    [Authorize]
    public async Task<ActionResult<UserDto>> UpdateMe([FromBody] UpdateUserRequestDto dto, CancellationToken ct)
    {
        var updated = await _userService.UpdateMeAsync(dto, ct);
        return Ok(updated);
    }
}

