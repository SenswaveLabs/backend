using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Devices.ValueObjects;
using Senswave.Devices.Domain.Operations.Entities;
using System.ComponentModel.DataAnnotations;

namespace Senswave.Devices.Domain.Devices.Entities;

public class Device : AuditableEntity
{
    public Guid OwnerId { get; set; }
    public Guid HomeReferenceId { get; set; }
    public Guid? RoomReferenceId { get; set; }

    public Operation? StateOperation { get; set; }

    [Required]
    public DeviceView View { get; set; } = new();

    public IList<Dashboard> Dashboards { get; set; } = [];
    public IList<Operation> Operations { get; set; } = [];
}
