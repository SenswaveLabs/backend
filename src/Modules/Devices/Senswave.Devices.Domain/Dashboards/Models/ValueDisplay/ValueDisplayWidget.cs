using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Dashboards.Models.ValueDisplay;

public class ValueDisplayWidget
{
    [JsonPropertyName("defaultDisplay")] 
    public string DefaultDisplay { get; set; } = string.Empty;
}