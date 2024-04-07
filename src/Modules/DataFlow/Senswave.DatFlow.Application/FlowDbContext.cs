using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Senswave.DataFlow.Domain.Entities;
using Senswave.Infrastructure.Extensions;
using Senswave.Infrastructure.Persistence;

namespace Senswave.DataFlow.Domain;

public class FlowDbContext(IOptions<PostgreSqlOptions> options) 
    : DbContext(options.GetPostgresOptions<FlowDbContext>())
{
    public DbSet<Subscribtion> Subscribtions { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("DataFlow");

        modelBuilder.Entity<Subscribtion>()
            .ToTable("Subscribtions");

        modelBuilder.Entity<Subscribtion>()
            .OwnsMany(x => x.Events)
            .ToTable("SubscribtionEvents");

        base.OnModelCreating(modelBuilder);
    }
}
