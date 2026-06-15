using BackendProject.Authentication.Jwt;
using BackendProject.Data;
using BackendProject.Middleware;
using BackendProject.Repositories.Interfaces;
using BackendProject.Repositories.Implementations;
using BackendProject.Redis;
using BackendProject.Services.Interfaces;
using BackendProject.Services.Implementations;
using Microsoft.EntityFrameworkCore;

namespace BackendProject.Extensions;

public static class ServiceRegistration
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        return services;
    }

    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IAuditLogService, AuditLogService>();

        services.AddScoped<ExceptionHandlingMiddleware>();
        services.AddScoped<RequestLoggingMiddleware>();

        return services;
    }
}

