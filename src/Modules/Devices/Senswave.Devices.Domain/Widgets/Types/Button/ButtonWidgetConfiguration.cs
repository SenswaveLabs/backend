using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Widgets.Types.Button;

public class ButtonWidgetConfiguration
{
    [JsonPropertyName("value")]
    public JsonNode Value { get; set; }
}
