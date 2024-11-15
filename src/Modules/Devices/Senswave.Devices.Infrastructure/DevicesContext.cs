using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Entities.Sharing;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Widgets.Entities;

namespace Senswave.Devices.Infrastructure;

public class DevicesContext(IOptions<PostgreSqlOptions> options) : DbContext(options.GetPostgresOptions<DevicesContext>())
{
    public DbSet<Device> Devices { get; set; }
    public DbSet<DeviceTile> DeviceTiles { get; set; }
    public DbSet<Dashboard> Dashboards { get; set; }
    public DbSet<Widget> Widgets { get; set; }
    public DbSet<Operation> Operations { get; set; }
    public DbSet<DeviceSharing> DeviceSharings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("Devices");

        modelBuilder.Entity<Device>()
            .ToTable("Devices")
            .HasOne(d => d.Tile)
            .WithOne(t => t.Device)
            .HasForeignKey<DeviceTile>(t => t.DeviceId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Device>()
            .HasMany(d => d.Operations)
            .WithOne(o => o.Device)
            .HasForeignKey(o => o.DeviceId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DeviceTile>()
            .ToTable("DeviceTiles")
            .HasOne(t => t.Operation)
            .WithMany()
            .HasForeignKey(t => t.OperationId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Device>()
            .HasMany(d => d.Dashboards)
            .WithOne(o => o.Device)
            .HasForeignKey(o => o.DeviceId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Dashboard>()
            .HasMany(d => d.Widgets)
            .WithOne(o => o.Dashboard)
            .HasForeignKey(o => o.DashboardId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Dashboard>()
            .ToTable("Dashboards");

        modelBuilder.Entity<Dashboard>()
            .OwnsOne(x => x.Layout)
            .ToTable("DashboardLayout");

        modelBuilder.Entity<Dashboard>()
            .OwnsOne(x => x.Bar)
            .ToTable("DashboardBarLayout");

        modelBuilder.Entity<Widget>()
            .ToTable("Widgets");

        modelBuilder.Entity<Widget>()
            .OwnsOne(x => x.Layout)
            .ToTable("WidgetLayout");

        modelBuilder.Entity<Widget>()
            .OwnsOne(x => x.Position)
            .ToTable("WidgetPosition");

        modelBuilder.Entity<Operation>()
            .ToTable("Operations");

        modelBuilder.Entity<Operation>()
            .Property(x => x.OperationConfiguration)
            .HasColumnType("jsonb");

        modelBuilder.Entity<Operation>()
            .OwnsMany(x => x.OperationValues)
            .ToTable("OperationValues");
        
        // Sharing
        modelBuilder.Entity<DeviceSharing>()
            .ToTable("DeviceSharing");

        modelBuilder.Entity<DeviceSharingInvitation>()
            .ToTable("DeviceSharingInvitation");

        base.OnModelCreating(modelBuilder);
    }
}
