using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Dashboards.Models.RadioButton;

public class RadioButtonOption
{
    [JsonPropertyName("optionName")]
    public string OptionName { get; set; } = string.Empty;
    
    [JsonPropertyName("icon")]
    public string Icon { get; set; } = string.Empty;

    [JsonPropertyName("value")]
    public string Value { get; set; } = string.Empty;
}