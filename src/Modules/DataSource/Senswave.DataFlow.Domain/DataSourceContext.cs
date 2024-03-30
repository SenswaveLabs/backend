using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Senswave.DataSources.Domain.BrokerConnections.Entities;
using Senswave.Infrastructure.Persistence;

namespace Senswave.DataSources.Domain;

public class DataSourceContext : DbContext
{
    private static DbContextOptions<DataSourceContext> GetDbContextOptions(IOptions<PostgreSqlOptions> options)
    {
        var connectionString = options.Value.ConnectionString;

        var builder = new DbContextOptionsBuilder<DataSourceContext>();
        builder.UseNpgsql(connectionString);

        return builder.Options;
    }
    public DataSourceContext(IOptions<PostgreSqlOptions> options) : base(GetDbContextOptions(options))
    {
    }

    public DbSet<BrokerConnection> BrokerConnections { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("DataSources");

        modelBuilder.Entity<BrokerConnection>()
            .ToTable("BrokerConnections");

        modelBuilder.Entity<BrokerConnection>()
            .OwnsOne(x => x.BrokerCredentials)
            .ToTable("BrokerCredentials");

        modelBuilder.Entity<BrokerConnection>()
            .OwnsOne(x => x.BrokerInfo)
            .ToTable("BrokerInfo");

        base.OnModelCreating(modelBuilder);
    }
}
