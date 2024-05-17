using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Devices.ValueObjects;
using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Domain.Devices.Entities;

public class Device : AuditableEntity
{
    public Guid OwnerId { get; set; }
    public Guid HomeReferenceId { get; set; }
    public Guid? RoomReferenceId { get; set; }

    // Turn on/off Operation
    public Operation? StateOperation { get; set; }
    public DeviceView View { get; set; }

    public IList<Dashboard> Dashboards { get; set; } = [];
    public IList<Operation> Operations { get; set; } = [];
}
