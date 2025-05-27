using Senswave.Devices.Domain.Widgets.Types.Base;
using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Widgets.Types.Display;

public sealed class DisplayWidgetConfiguration : BaseWidgetConfiguration
{
    [JsonPropertyName("unit")]
    public string Unit { get; set; } = string.Empty;
}
