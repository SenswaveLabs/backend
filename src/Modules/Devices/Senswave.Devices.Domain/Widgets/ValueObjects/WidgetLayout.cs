using Senswave.Devices.Domain.Widgets.Entities;

namespace Senswave.Devices.Domain.Widgets.ValueObjects;

public class WidgetLayout
{
    public Widget Widget { get; set; }

    public string Name { get; set; }
    public string IconReference { get; set; }
}
