using Senswave.Devices.Domain.Dashboards.ValueObjects;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Widgets.Entities;

namespace Senswave.Devices.Domain.Dashboards.Entities;

public class Dashboard : AuditableEntity
{
    public Guid OwnerId { get; set; } //TODO: Should be taken from device

    public Guid DeviceId { get; set; }
    public Device Device { get; set; }

    public DashboardBar Bar { get; set; }
    public DashboardLayout Layout { get; set; }

    public IList<Widget> Widgets { get; set; } = [];
}
