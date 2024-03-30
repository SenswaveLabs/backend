using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Senswave.Infrastructure.Persistence;
using Senswave.Users.Domain.Entity;

namespace Senswave.Users.Domain;

public class UserContext : IdentityDbContext<User>
{
    private static DbContextOptions<UserContext> GetDbContextOptions(IOptions<PostgreSqlOptions> options)
    {
        var connectionString = options.Value.ConnectionString;

        var builder = new DbContextOptionsBuilder<UserContext>();
        builder.UseNpgsql(connectionString);

        return builder.Options;
    }

    public UserContext(IOptions<PostgreSqlOptions> options) : base(GetDbContextOptions(options))
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}
