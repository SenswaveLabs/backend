using Microsoft.EntityFrameworkCore;
using Senswave.DataSource.Domain.Entities;

namespace Senswave.DataSource.Domain;

public class DataSourceContext(DbContextOptions<DataSourceContext> dbContextOptions) : DbContext(dbContextOptions)
{
    public DbSet<Connection> DataSources { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("datasources");

        modelBuilder.Entity<Connection>()
            .ToTable("Connection");

        modelBuilder.Entity<Connection>()
            .OwnsOne(x => x.BrokerCredentials)
            .ToTable("BrokerCredentials");

        modelBuilder.Entity<Connection>()
            .OwnsOne(x => x.BrokerConnection)
            .ToTable("BrokerConnection");

        base.OnModelCreating(modelBuilder);
    }
}
