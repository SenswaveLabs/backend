using Senswave.Devices.Domain.Widgets.Enums;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Widgets.Models;

public class DisplayWidgetModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;

    public WidgetType Type { get; set; }

    public bool Enabled { get; set; }

    public JsonObject Display { get; set; }

    public JsonObject Position { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
