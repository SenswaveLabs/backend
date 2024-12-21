using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Senswave.Automations.Domain.Entities;
using Senswave.Infrastructure.Extensions;
using Senswave.Infrastructure.Persistence;
using Senswave.Shared.Consts;

namespace Senswave.Automations.Infrastructure;

public class AutomationsContext(IOptions<PostgreSqlOptions> options) : DbContext(options.GetPostgresOptions<AutomationsContext>())
{
    public DbSet<Automation> Automations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("Automations");

        modelBuilder
            .Entity<Automation>()
            .OwnsMany(x => x.Results);

        modelBuilder
            .Entity<Automation>()
            .OwnsMany(x => x.Conditions);

        modelBuilder
            .Entity<Automation>()
            .HasIndex(v => new { v.Name, v.HomesReferenceId })
            .IsUnique()
            .HasDatabaseName("UX_Home_AutomationName");
    }
}
