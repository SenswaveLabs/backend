using Senswave.Devices.Domain.Dashboards.ValueObjects;
using Senswave.Devices.Domain.Devices.Entities;

namespace Senswave.Devices.Domain.Dashboards.Entities;

public class Dashboard : AuditableEntity
{
    public Guid OwnerId { get; set; }

    public Device Device { get; set; }

    public DashboardBar Bar { get; set; }
    public DashboardLayout Layout { get; set; }

    public IList<Widget> Widgets { get; set; } = [];
}
