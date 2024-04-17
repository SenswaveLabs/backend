using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.ValueObjects;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Infrastructure.Persistence;

namespace Senswave.Devices.Infrastructure;

public class DevicesContext(IOptions<PostgreSqlOptions> options) : DbContext(options.GetPostgresOptions<DevicesContext>())
{
    public DbSet<Device> Devices { get; set; }
    public DbSet<Dashboard> Dashboards { get; set; }
    public DbSet<Widget> Widgets { get; set; }
    public DbSet<Operation> Operations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("Devices");

        modelBuilder.Entity<Device>()
            .ToTable("Devices");

        modelBuilder.Entity<Device>()
            .OwnsOne(x => x.View)
            .ToTable("DeviceView");

        modelBuilder.Entity<Device>()
            .OwnsOne(x => x.Operation)
            .ToTable("DeviceStateOperation");

        modelBuilder.Entity<Dashboard>()
            .ToTable("Dashboards");

        modelBuilder.Entity<Dashboard>()
            .OwnsOne(x => x.Layout)
            .ToTable("DashboardLayout");

        modelBuilder.Entity<Dashboard>()
            .OwnsOne(x => x.BarLayout)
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
            .Property(x => x.OperationValue)
            .HasColumnType("jsonb");

        base.OnModelCreating(modelBuilder);
    }
}
