using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Shared.Consts;
using System.ComponentModel.DataAnnotations;

namespace Senswave.Devices.Domain.Dashboards.ValueObjects;

public class WidgetLayout
{
    public Widget Widget { get; set; }

    [MaxLength(EntitiesConst.Icons.NameLength)]
    public string Icon { get; set; } = string.Empty;

    [Required]
    [MinLength(EntitiesConst.Names.MinLength)]
    [MaxLength(EntitiesConst.Names.MaxLength)]
    public string Name { get; set; } = string.Empty;
}
