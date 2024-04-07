using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Senswave.DataSources.Domain.BrokerConnections.Entities;
using Senswave.Infrastructure.Persistence;
using Senswave.Infrastructure.Extensions;

namespace Senswave.DataSources.Domain;

public class DataSourceContext(IOptions<PostgreSqlOptions> options) : DbContext(options.GetPostgresOptions<DataSourceContext>())
{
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
