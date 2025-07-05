using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.ShareDevices.Entites;
using Senswave.Shared.Entities;
using System.ComponentModel.DataAnnotations;

namespace Senswave.Devices.Domain.Devices.Entities;

public class Device : AuditableEntity
{
    public Guid HomeReferenceId { get; set; }

    public HomeReference HomeReference { get; set; } = new();
    
    // Reference is not needed it is used like a tag
    public Guid? RoomReferenceId { get; set; }

    [MaxLength(AllowedLengths.Icons.MaxLength)]
    public string Icon { get; set; } = string.Empty;

    [Required]
    [MinLength(AllowedLengths.Names.MinLength)]
    [MaxLength(AllowedLengths.Names.MaxLength)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public DeviceTile Tile { get; set; } = new();

    public IList<DeviceSharing> DeviceSharings { get; set; } = [];

    public IList<Dashboard> Dashboards { get; set; } = [];

    public IList<Operation> Operations { get; set; } = [];

    public IList<DataSourceDataReference> DataReferences { get; set; } = [];
}
