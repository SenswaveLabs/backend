using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Senswave.Infrastructure.Persistence;
using Senswave.Infrastructure.Extensions;
using Senswave.DataSources.Domain.Brokers.Entities;

namespace Senswave.DataSources.Infrastructure;

public class DataSourceContext(IOptions<PostgreSqlOptions> options) : DbContext(options.GetPostgresOptions<DataSourceContext>())
{
    public DbSet<Broker> Brokers { get; set; }
    public DbSet<Subscribtion> Subscribtions { get; set; }
    public DbSet<Domain.Brokers.Entities.Connection> Connections { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<Log> Logs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("DataSources");

        modelBuilder.Entity<Broker>()
            .HasOne(x => x.Connection)
            .WithOne(x => x.Broker)
            .HasForeignKey<Domain.Brokers.Entities.Connection>(x => x.BrokerId)
            .IsRequired();

        modelBuilder.Entity<Broker>()
            .ToTable("Brokers");

        modelBuilder.Entity<Broker>()
            .OwnsOne(x => x.BrokerInfo)
            .ToTable("BrokerInfo");

        modelBuilder.Entity<Subscribtion>()
            .ToTable("Subscribtions");

        modelBuilder.Entity<Domain.Brokers.Entities.Connection>()
            .ToTable("Connections");

        modelBuilder.Entity<Session>()
            .ToTable("Sessions");

        modelBuilder.Entity<Log>()
            .ToTable("Logs");

        base.OnModelCreating(modelBuilder);
    }
}
