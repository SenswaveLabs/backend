using Senswave.Devices.Domain.Widgets.Types.Interfaces;
using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Widgets.Types.AbstractValueWidget;

public abstract class ValueWidget : BaseWidget, IValueOption
{
    [JsonPropertyName("value")]
    public string Value { get; set; } = string.Empty;

    public override string AssembleValue(string value, string currentValue)
    {
        return Value;
    }
}
