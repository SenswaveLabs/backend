using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Senswave.Automations.Domain.Entities;
using Senswave.Infrastructure.Extensions;
using Senswave.Infrastructure.Persistence;

namespace Senswave.Automations.Infrastructure;

internal class AutomationContext(IOptions<PostgreSqlOptions> options) : DbContext(options.GetPostgresOptions<AutomationContext>())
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
    }
}
