using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Senswave.Automations.Domain.Entities;
using Senswave.Infrastructure.Extensions;
using Senswave.Infrastructure.Persistence;

namespace Senswave.Automations.Infrastructure;

public class AutomationsContext(IOptions<PostgreSqlOptions> options) : DbContext(options.GetPostgresOptions<AutomationsContext>())
{
    public DbSet<Automation> Automations { get; set; }
    public DbSet<AutomationCondition> AutomationConditions { get; set; }
    public DbSet<AutomationResult> AutomationResults { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("Automations");
        modelBuilder.Entity<AutomationCondition>()
            .Property(c => c.ConditionConfiguration)
            .HasConversion(v => v.ToJsonString(null), 
                v => JsonObject.Parse(v, null, default)!.AsObject());

        modelBuilder.Entity<AutomationResult>()
            .Property(r => r.ValueToSend)
            .HasConversion(v => v.ToJsonString(null),
                v => JsonNode.Parse(v, null, default)!.AsValue());
        
        modelBuilder.Entity<Automation>()
            .HasMany(a => a.Results)
            .WithOne(r => r.Automation)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Automation>()
            .HasMany(a => a.Conditions)
            .WithOne(c => c.Automation)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder
            .Entity<Automation>()
            .HasIndex(v => new { v.Name, v.HomesReferenceId })
            .IsUnique()
            .HasDatabaseName("UX_Home_AutomationName");
    }
}
