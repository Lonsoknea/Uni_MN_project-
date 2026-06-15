using BackendProject.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendProject.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<OAuthAccount> OAuthAccounts => Set<OAuthAccount>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Many-to-many mapping for Roles <-> Permissions and Users <-> Roles.
        // Configurations for junction tables are provided via IEntityTypeConfiguration.
        modelBuilder.Entity<UserRole>().ToTable("UserRoles");
        modelBuilder.Entity<RolePermission>().ToTable("RolePermissions");

        base.OnModelCreating(modelBuilder);
    }
}

