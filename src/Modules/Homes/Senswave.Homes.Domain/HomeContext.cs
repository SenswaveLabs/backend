using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Infrastructure.Extensions;
using Senswave.Infrastructure.Persistence;

namespace Senswave.Homes.Domain;

public class HomeContext(IOptions<PostgreSqlOptions> options): DbContext(options.GetPostgresOptions<HomeContext>())
{
    
    public DbSet<Home> Homes { get; set; } 
    public DbSet<Location> Locations { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("Homes");

        modelBuilder.Entity<Home>().ToTable("Homes");
        modelBuilder.Entity<Location>().ToTable("Locations");

        modelBuilder.Entity<Location>()
            .OwnsOne(x => x.GeographicLocalisation)
            .ToTable("GeographicLocalisations");

        modelBuilder.Entity<Home>()
            .HasOne(x => x.Location)
            .WithOne(x => x.Home)
            .HasForeignKey<Location>(l => l.HomeId)
            .IsRequired();
        
        base.OnModelCreating(modelBuilder);
    }
}