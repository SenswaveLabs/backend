using Senswave.Devices.Domain.Widgets.Entities;

namespace Senswave.Devices.Domain.Widgets.ValueObjects;

public class WidgetPosition
{
    public Widget Widget { get; set; }

    public int X { get; set; }
    public int Y { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
}
