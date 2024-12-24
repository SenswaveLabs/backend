using System.Text.Json.Serialization;

namespace Senswave.Homes.EndTests.Models;

public class PatchHomeRequest
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = string.Empty;

    // Location Details
    [JsonPropertyName("latitude")]
    public double Latitude { get; set; } = 0.0;

    [JsonPropertyName("longitude")]
    public double Longitude { get; set; } = 0.0;
}