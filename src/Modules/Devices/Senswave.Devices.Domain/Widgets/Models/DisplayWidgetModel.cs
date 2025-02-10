using Senswave.Devices.Domain.Widgets.Enums;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Widgets.Models;

public class DisplayWidgetModel
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public WidgetType Type { get; set; }

    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; }

    [JsonPropertyName("configuration")]
    public JsonObject Configuration { get; set; }

    [JsonPropertyName("updatedAtUtc")]
    public DateTime UpdatedAtUtc { get; set; }

    [JsonPropertyName("createdAtUtc")]
    public DateTime CreatedAtUtc { get; set; }
}
