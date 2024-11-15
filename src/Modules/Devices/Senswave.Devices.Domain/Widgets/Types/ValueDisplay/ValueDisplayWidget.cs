using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Widgets.Types.ValueDisplay;

public class ValueDisplayWidget
{
    [JsonPropertyName("defaultDisplay")]
    public string DefaultDisplay { get; set; } = string.Empty;
}