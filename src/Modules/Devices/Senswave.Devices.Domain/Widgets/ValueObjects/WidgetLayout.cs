using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Shared.Entities;
using System.ComponentModel.DataAnnotations;

namespace Senswave.Devices.Domain.Widgets.ValueObjects;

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
