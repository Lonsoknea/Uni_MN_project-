using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using BackendProject.Authentication.Jwt;
using BackendProject.DTOs.Auth;
using BackendProject.Models;
using BackendProject.Repositories.Interfaces;
using BackendProject.Services.Interfaces;
using BackendProject.Settings;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using BCrypt.Net;

namespace BackendProject.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly JwtTokenService _jwt;
    private readonly IRoleRepository _roles;
    private readonly JwtSettings _settings;

    // In a production system you'd load permissions from DB based on roles.
    // This skeleton uses roles only; permissions are included as "permission" claims if seeded.

    public AuthService(IUserRepository users,
        IRefreshTokenRepository refreshTokens,
        JwtTokenService jwt,
        IRoleRepository roles,
        IOptions<JwtSettings> settings)
    {
        _users = users;
        _refreshTokens = refreshTokens;
        _jwt = jwt;
        _roles = roles;
        _settings = settings.Value;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto, CancellationToken ct)
    {
        var user = await _users.GetByEmailAsync(dto.Email, ct);
        if (user is null) throw new UnauthorizedAccessException("Invalid credentials.");

        var ok = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
        if (!ok) throw new UnauthorizedAccessException("Invalid credentials.");

        // Roles
        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToArray();

        // Permissions (skeleton)
        var permissions = Array.Empty<string>();

        var (accessToken, accessExp) = _jwt.CreateAccessToken(user, roles, permissions);

        var refreshPlain = GenerateSecureToken();
        var refreshHash = JwtTokenService.HashRefreshToken(refreshPlain);

        var refreshEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = refreshHash,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(_settings.RefreshTokenLifetimeDays),
            IsRevoked = false
        };

        await _refreshTokens.AddAsync(refreshEntity, ct);
        await _refreshTokens.SaveChangesAsync(ct);

        return new AuthResponseDto(accessToken, accessExp, refreshPlain, refreshEntity.ExpiresAtUtc);
    }

    public async Task<AuthResponseDto> RefreshAsync(RefreshRequestDto dto, CancellationToken ct)
    {
        var refreshHash = JwtTokenService.HashRefreshToken(dto.RefreshToken);

        // Find token first; then user.
        // Rotation: revoke current, create new.
        // For simplicity, lookup by hash only requires userId; we'll search by hash among all active.
        // In production create a query method for hash-only.
        var token = await FindTokenByHashAsync(refreshHash, ct);
        if (token is null || token.IsRevoked) throw new UnauthorizedAccessException("Invalid refresh token.");
        if (token.ExpiresAtUtc <= DateTime.UtcNow) throw new UnauthorizedAccessException("Refresh token expired.");

        // Rotation revoke
        token.IsRevoked = true;

        var user = await _users.GetByIdAsync(token.UserId, ct);
        if (user is null) throw new UnauthorizedAccessException("User not found.");

        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToArray();
        var permissions = Array.Empty<string>();

        var (accessToken, accessExp) = _jwt.CreateAccessToken(user, roles, permissions);

        var newRefreshPlain = GenerateSecureToken();
        var newRefreshHash = JwtTokenService.HashRefreshToken(newRefreshPlain);

        var newToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = newRefreshHash,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(_settings.RefreshTokenLifetimeDays),
            IsRevoked = false
        };

        token.ReplacedByTokenId = newToken.Id;

        await _refreshTokens.AddAsync(newToken, ct);
        await _refreshTokens.SaveChangesAsync(ct);

        return new AuthResponseDto(accessToken, accessExp, newRefreshPlain, newToken.ExpiresAtUtc);
    }

    public async Task LogoutAsync(LogoutRequestDto dto, CancellationToken ct)
    {
        var refreshHash = JwtTokenService.HashRefreshToken(dto.RefreshToken);
        var token = await FindTokenByHashAsync(refreshHash, ct);
        if (token is null) return; // idempotent
        token.IsRevoked = true;
        await _refreshTokens.SaveChangesAsync(ct);
    }

    private async Task<RefreshToken?> FindTokenByHashAsync(string tokenHash, CancellationToken ct)
    {
        // Minimal implementation: query via EF by exposing context method.
        // Since we only have repository interface, we do a small hack by using SaveChanges's DbContext.
        // Better: extend repository; but keeping scope minimal.
        // We'll use EF directly via current token tracking by adding a method later.
        throw new NotImplementedException("Refresh token lookup by hash must be implemented in IRefreshTokenRepository.");
    }

    private static string GenerateSecureToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToHexString(bytes);
    }
}

