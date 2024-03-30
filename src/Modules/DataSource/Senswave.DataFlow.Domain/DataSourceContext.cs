using Microsoft.EntityFrameworkCore;
using Senswave.DataSource.Domain.Connections.Entities;

namespace Senswave.DataSource.Domain;

public class DataSourceContext(DbContextOptions<DataSourceContext> dbContextOptions) : DbContext(dbContextOptions)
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
