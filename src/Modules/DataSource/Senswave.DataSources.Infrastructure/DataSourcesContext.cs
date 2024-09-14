using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Senswave.Infrastructure.Persistence;
using Senswave.Infrastructure.Extensions;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Sessions.Entities;

namespace Senswave.DataSources.Infrastructure;

public class DataSourcesContext(IOptions<PostgreSqlOptions> options) : DbContext(options.GetPostgresOptions<DataSourcesContext>())
{
    public DbSet<Broker> Brokers { get; set; }
    public DbSet<Subscribtion> Subscribtions { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<Log> Logs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("DataSources");

        modelBuilder.Entity<Broker>()
            .ToTable("Brokers");

        modelBuilder.Entity<Broker>()
            .OwnsOne(x => x.BrokerInfo)
            .ToTable("BrokerInfo");

        modelBuilder.Entity<Subscribtion>()
            .ToTable("Subscribtions");

        modelBuilder.Entity<Session>()
            .ToTable("Sessions");

        modelBuilder.Entity<Log>()
            .ToTable("Logs");

        base.OnModelCreating(modelBuilder);
    }
}
