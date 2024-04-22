using Senswave.Devices.Domain.Dashboards.Entities;

namespace Senswave.Devices.Domain.Dashboards.ValueObjects;

public class WidgetLayout
{
    public Widget Widget { get; set; }

    public string Name { get; set; }
    public string Icon { get; set; }
}
