using BackendProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendProject.Data.Configurations;

public class OAuthAccountConfiguration : IEntityTypeConfiguration<OAuthAccount>
{
    public void Configure(EntityTypeBuilder<OAuthAccount> builder)
    {
        builder.HasIndex(x => new { x.Provider, x.ProviderUserId }).IsUnique();
        builder.Property(x => x.Provider).HasMaxLength(32);
        builder.Property(x => x.ProviderUserId).HasMaxLength(128);
    }
}

