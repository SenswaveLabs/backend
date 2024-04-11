using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Senswave.Infrastructure.Persistence;
using Senswave.Infrastructure.Extensions;
using Senswave.DataSources.Domain.Brokers.Entities;

namespace Senswave.DataSources.Domain;

public class DataSourceContext(IOptions<PostgreSqlOptions> options) : DbContext(options.GetPostgresOptions<DataSourceContext>())
{
    public DbSet<Broker> BrokerConnections { get; set; }
    public DbSet<Subscribtion> Subscribtions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("DataSources");

        modelBuilder.Entity<Broker>()
            .ToTable("BrokerConnections");

        modelBuilder.Entity<Broker>()
            .OwnsOne(x => x.BrokerCredentials)
            .ToTable("BrokerCredentials");

        modelBuilder.Entity<Broker>()
            .OwnsOne(x => x.BrokerInfo)
            .ToTable("BrokerInfo");

        modelBuilder.Entity<Subscribtion>()
            .ToTable("Subscribtions");

        modelBuilder.Entity<Subscribtion>()
            .OwnsMany(x => x.Events)
            .ToTable("SubscribtionEvents");

        base.OnModelCreating(modelBuilder);
    }
}
