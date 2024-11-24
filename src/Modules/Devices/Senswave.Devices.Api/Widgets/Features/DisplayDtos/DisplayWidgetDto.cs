using System.Text.Json.Nodes;

namespace Senswave.Devices.Api.Widgets.Features.DisplayWidgets;

public class DisplayWidgetDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;

    public string Type { get; set; }

    public bool Enabled { get; set; }

    public JsonObject Display { get; set; }

    public JsonObject Position { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
