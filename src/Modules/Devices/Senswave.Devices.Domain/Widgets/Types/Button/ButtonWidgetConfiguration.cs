using Senswave.Devices.Domain.Widgets.Types.Base;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Widgets.Types.Button;

public class ButtonWidgetConfiguration : BaseWidgetConfiguration
{
    [JsonPropertyName("value")]
    public JsonValue Value { get; set; }
}
