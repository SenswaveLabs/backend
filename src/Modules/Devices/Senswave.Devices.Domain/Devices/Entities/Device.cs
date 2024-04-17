using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Devices.ValueObjects;

namespace Senswave.Devices.Domain.Devices.Entities;

public class Device : AuditableEntity
{
    public Guid OwnerId { get; set; }
    public Guid RoomId { get; set; }

    public DeviceStateOperation Operation { get; set; }
    public DeviceView View { get; set; }

    public IList<Dashboard> Dashboards { get; set; } = [];
}
