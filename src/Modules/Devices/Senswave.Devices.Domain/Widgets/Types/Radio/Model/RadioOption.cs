using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Widgets.Types.Radio.Model;

public class RadioOption
{
    [JsonPropertyName("optionName")]
    public string OptionName { get; set; }

    [JsonPropertyName("displayName")]
    public string DisplayName { get; set; }

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = string.Empty;
}
