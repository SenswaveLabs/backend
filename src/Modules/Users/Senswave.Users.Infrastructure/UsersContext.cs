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
    public const string SchemaName = "Users";

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema(SchemaName);
    }
}
