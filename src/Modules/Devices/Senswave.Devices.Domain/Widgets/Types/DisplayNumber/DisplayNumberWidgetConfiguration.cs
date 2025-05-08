using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Widgets.Types.DisplayNumber;

public sealed class DisplayNumberWidgetConfiguration
{
    [JsonPropertyName("unit")]
    public string Unit { get; set; } = string.Empty;
}
