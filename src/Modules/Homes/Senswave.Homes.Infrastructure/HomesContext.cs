using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Infrastructure.Extensions;
using Senswave.Infrastructure.Persistence;

namespace Senswave.Homes.Infrastructure;

public class HomesContext(IOptions<PostgreSqlOptions> options) : DbContext(options.GetPostgresOptions<HomesContext>())
{
    public DbSet<Home> Homes { get; set; }
    public DbSet<Room> Rooms { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("Homes");

        modelBuilder.Entity<Home>()
            .ToTable("Homes");

        modelBuilder.Entity<Home>()
            .OwnsOne(x => x.Location)
            .ToTable("Location");

        modelBuilder.Entity<Room>()
            .ToTable("Rooms");

        base.OnModelCreating(modelBuilder);
    }
}