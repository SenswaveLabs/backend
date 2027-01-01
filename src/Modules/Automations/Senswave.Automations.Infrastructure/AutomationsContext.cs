using Microsoft.EntityFrameworkCore;
using Senswave.Automations.Domain.Entities;
using Senswave.Infrastructure.Extensions;
using Senswave.Infrastructure.Persistence;
using System.Text.Json.Nodes;

namespace Senswave.Automations.Infrastructure;

public class AutomationsContext(IOptions<PostgreSqlOptions> options, TimeProvider timeProvider) : DbContext(options.GetPostgresOptions<AutomationsContext>(timeProvider))
{
    public DbSet<Automation> Automations { get; set; }
    public DbSet<AutomationCondition> AutomationConditions { get; set; }
    public DbSet<AutomationResult> AutomationResults { get; set; }
    public DbSet<AutomationTrigger> AutomationTriggers { get; set; }
    public DbSet<HomeReference> HomeReferences { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("Automations");

        modelBuilder.Entity<AutomationCondition>(entity =>
        {
            entity.Property(c => c.Configuration)
                .HasConversion(v => v.ToJsonString(null),
                    v => JsonNode.Parse(v, null, default)!.AsObject());
        });

        modelBuilder.Entity<AutomationTrigger>(entity =>
        {
            entity.Property(t => t.Configuration)
                .HasConversion(v => v.ToJsonString(null),
                    v => JsonNode.Parse(v, null, default)!.AsObject());

            entity.HasIndex("AutomationId", nameof(AutomationTrigger.OperationId))
                .IsUnique()
                .HasDatabaseName("UX_AutomationTrigger_Automation_Operation");
        });

        modelBuilder.Entity<AutomationResult>(entity =>
        {
            entity.Property(r => r.Configuration)
                .HasConversion(v => v.ToJsonString(null),
                    v => JsonNode.Parse(v, null, default)!.AsObject());
        });

        modelBuilder.Entity<Automation>(entity =>
        {
            entity.ToTable("Automations");

            entity.HasIndex(v => new { v.Name, v.HomeReferenceId })
                .IsUnique()
                .HasDatabaseName("UX_Home_AutomationName");

            entity.HasMany(a => a.Results)
                .WithOne(r => r.Automation)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(a => a.Conditions)
                .WithOne(c => c.Automation)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(a => a.Triggers)
                .WithOne(t => t.Automation)
                .HasForeignKey("AutomationId")
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(a => a.HomesReference)
                .WithMany(hr => hr.Automations)
                .HasForeignKey(a => a.HomeReferenceId);

            entity.ComplexProperty(a => a.Review, review =>
            {
                review.Property(r => r.Type).HasColumnName("ReviewType");
                review.Property(r => r.DeletedOperations).HasColumnName("ReviewDeletedOperations");
            });

            // The column names are those the columns had as plain properties of the automation.
            entity.ComplexProperty(a => a.RunState, state =>
            {
                state.Property(s => s.LastTriggeredAtUtc).HasColumnName("LastTriggeredAtUtc");

                state.ComplexProperty(s => s.Daily, daily =>
                {
                    daily.Property(d => d.DayUtc).HasColumnName("RunsDayUtc");
                    daily.Property(d => d.Count).HasColumnName("RunsToday");
                });
            });
        });

        modelBuilder.Entity<HomeReference>(entity =>
        {
            entity.ToTable("HomeReferences")
                .HasIndex(hr => new { hr.OwnerId, hr.HomeId })
                .IsUnique()
                .HasDatabaseName("UX_HomeReference_OwnerId_HomeId");

            entity.ComplexProperty(hr => hr.DailyRuns, daily =>
            {
                daily.Property(d => d.DayUtc).HasColumnName("RunsDayUtc");
                daily.Property(d => d.Count).HasColumnName("RunsToday");
            });
        });

    }
}
