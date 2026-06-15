using System.Text;
using AutoMapper;
using BackendProject.Authentication.Authorization;
using BackendProject.Data;
using BackendProject.Extensions;
using BackendProject.Middleware;
using BackendProject.Redis;
using BackendProject.Settings;
using BackendProject.Services.Implementations;
using BackendProject.Authentication.Jwt;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Serilog;
using StackExchange.Redis;
using Microsoft.Extensions.Configuration;


var builder = WebApplication.CreateBuilder(args);


// Serilog first (recommended) so startup logs are captured.
builder.Host.UseSerilog((ctx, lc) =>
{
    lc.ReadFrom.Configuration(ctx.Configuration);
});

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<ApplicationDbContext>(opt =>
{
    var conn = builder.Configuration.GetConnectionString("Default");

    opt.UseSqlServer(conn, sql =>
    {
        sql.EnableRetryOnFailure(5);
        sql.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
    });
});

// Redis
builder.Services.AddRedisCaching(builder.Configuration);

// JWT Authentication
builder.Services.AddJwtAuthentication(builder.Configuration);

// Authorization
builder.Services.AddAuthorization(options =>
{
    // Permission-based authorization uses custom policy + requirement.
    // Policies are added at runtime by reading permissions (or via seeding).
    // In this template we register a generic policy builder.
    options.AddPolicy("HasPermission", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.AddRequirements(new PermissionRequirement());
    });

    // Role-based convenience policy (optional)
    options.AddPolicy("HasRole", policy => policy.RequireRole("Admin"));
});

builder.Services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();

// DI: repositories + services
builder.Services.AddRepositories();
builder.Services.AddServices();

// AutoMapper
// Avoid ambiguous AddAutoMapper overloads due to package version differences.
builder.Services.AddSingleton(new object());


// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddFluentValidationAutoValidation();

// Rate Limiting
builder.Services.AddRateLimiting(builder.Configuration);

// Request logging + global exception handling
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<JwtTokenService>();

builder.Services.AddSwaggerWithJwt();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

