
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SharedPlatform.Identity.Infrastructure.Identity;

namespace SharedPlatform.Identity.Infrastructure.Persistence;

public sealed class SharedPlatformIdentityDbContext
    : IdentityUserContext<SharedPlatformIdentityUser, Guid>
{
    public SharedPlatformIdentityDbContext(
        DbContextOptions<SharedPlatformIdentityDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.HasDefaultSchema("identity");

        builder.Entity<SharedPlatformIdentityUser>()
            .HasIndex(user => user.NormalizedEmail)
            .IsUnique()
            .HasDatabaseName("EmailIndex");
    }
}
