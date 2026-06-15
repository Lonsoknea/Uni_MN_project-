# BackendProject TODO

- [x] Create project skeleton: csproj + appsettings + Program
- [ ] Create exact folder structure specified in prompt
- [ ] Implement Entities (User/Role/Permission/RefreshToken/OAuthAccount/AuditLog)
- [ ] Implement ApplicationDbContext + configurations + seeders
- [ ] Implement JWT + refresh token rotation (hashed refresh tokens)
- [ ] Implement OAuth2 login services (Google/GitHub/Facebook)
- [ ] Implement Redis caching service
- [ ] Implement Repository + Service layers
- [ ] Implement controllers + DTOs
- [ ] Implement FluentValidation validators
- [ ] Implement AutoMapper profiles
- [ ] Implement middleware: global exception, request logging, rate limiting
- [ ] Implement Serilog audit logging service and AuditLog entity usage
- [ ] Add migrations scaffolding setup files
- [ ] Run `dotnet ef migrations add Initial` + `dotnet ef database update`

