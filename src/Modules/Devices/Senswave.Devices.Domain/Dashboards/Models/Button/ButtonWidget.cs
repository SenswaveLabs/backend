using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Dashboards.Models.Button;

public class ButtonWidget
{
    // Button Widget contains only one value that may be trigger while clicking
    
    [JsonPropertyName("value")] 
    public string Value { get; set; } = string.Empty;
}