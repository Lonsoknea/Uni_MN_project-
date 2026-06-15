# BackendProject

Production-ready ASP.NET Core 9 Web API backend with:

- JWT access tokens + refresh token rotation (hashed refresh tokens)
- Refresh token persistence in SQL Server
- Role-based + permission-based authorization (policy + requirements)
- OAuth2 login (Google/GitHub/Facebook) integration points
- Redis caching
- Serilog logging
- FluentValidation
- AutoMapper
- Global exception handling + request/audit logging middleware
- Repository + service layers
- EF Core code-first with initial migration + seeders

## Prerequisites

- .NET SDK (supports ASP.NET Core 9)
- SQL Server
- Redis (optional but recommended)

## How to run

### 1) Update configuration

Edit `appsettings.json` (or user-secrets / environment variables) for:

- ConnectionStrings:Default
- Redis:Host
- Jwt:* settings

### 2) Apply migrations

```bash
dotnet ef database update
```

### 3) Run

```bash
dotnet run
```

Swagger is enabled at `/swagger`.

