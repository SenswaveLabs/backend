using Senswave.Devices.Domain.Dashboards.Entities;
using System.ComponentModel.DataAnnotations;

namespace Senswave.Devices.Domain.Dashboards.ValueObjects;

public class WidgetPosition
{
    public Widget Widget { get; set; }

    [Range(0, 10)]
    public int X { get; set; }
    [Range(0, 10)]
    public int Y { get; set; }
    [Range(0, 10)]
    public int Width { get; set; }
    [Range(0, 10)]
    public int Height { get; set; }
}
