using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Dashboards.Models.Switch;

public class SwitchWidget
{
    [JsonPropertyName("onValue")] 
    public string OnValue { get; set; } = string.Empty;

    [JsonPropertyName("offValue")] 
    public string OffValue { get; set; } = string.Empty;
}