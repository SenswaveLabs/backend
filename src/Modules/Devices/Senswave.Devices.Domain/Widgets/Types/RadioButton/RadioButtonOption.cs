using Senswave.Devices.Domain.Widgets.Types.Interfaces;
using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Widgets.Types.RadioButton;

public class RadioButtonOption : IValueOption
{
    [JsonPropertyName("order")]
    public int Order { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = string.Empty;

    [JsonPropertyName("value")]
    public string Value { get; set; } = string.Empty;
}