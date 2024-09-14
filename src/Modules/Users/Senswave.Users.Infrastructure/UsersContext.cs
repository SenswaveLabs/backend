using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Senswave.Infrastructure.Persistence;
using Senswave.Users.Domain.Entity;
using Senswave.Infrastructure.Extensions;

namespace Senswave.Users.Infrastructure;

public class UsersContext(IOptions<PostgreSqlOptions> options) : IdentityDbContext<User, IdentityRole<Guid>, Guid>(options.GetPostgresOptions<UsersContext>())
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var schema = "Users";

        modelBuilder
            .Entity<User>()
            .ToTable("Users", schema);

        modelBuilder
            .Entity<IdentityRole<Guid>>()
            .ToTable("Roles", schema);

        modelBuilder
            .Entity<IdentityUserClaim<Guid>>()
            .ToTable("UserClaims", schema);

        modelBuilder
            .Entity<IdentityUserRole<Guid>>()
            .ToTable("UserRoles", schema);

        modelBuilder
            .Entity<IdentityUserLogin<Guid>>()
            .ToTable("UserLogins", schema);

        modelBuilder
            .Entity<IdentityRoleClaim<Guid>>()
            .ToTable("RoleClaims", schema);

        modelBuilder
            .Entity<IdentityUserToken<Guid>>()
            .ToTable("UserTokens", schema);
    }
}
