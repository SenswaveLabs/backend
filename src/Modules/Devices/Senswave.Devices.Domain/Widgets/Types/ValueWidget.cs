using Senswave.Devices.Domain.Widgets.Types.Interfaces;
using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Widgets.Types;

public abstract class ValueWidget : BaseWidget, IValueOption
{
    [JsonPropertyName("value")]
    public string Value { get; set; } = string.Empty;
}
