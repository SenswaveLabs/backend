using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Shared.Consts;
using System.ComponentModel.DataAnnotations;

namespace Senswave.Devices.Domain.Devices.ValueObjects;

public class DeviceView
{
    public Device Device { get; set; }

    [MaxLength(EntitiesConst.Icons.NameLength)]
    public string Icon { get; set; } = string.Empty;

    [Required]
    [MinLength(EntitiesConst.Names.MinLength)]
    [MaxLength(EntitiesConst.Names.MaxLength)]
    public string Name { get; set; } = string.Empty;
}
