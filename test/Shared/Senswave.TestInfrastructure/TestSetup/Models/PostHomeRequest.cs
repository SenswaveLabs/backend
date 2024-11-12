using System.Text.Json.Serialization;

namespace Senswave.TestInfrastructure.TestSetup.Models;

public class PostHomeRequest
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = string.Empty;

    [JsonPropertyName("latitude")]
    public double Latitude { get; set; } = 0.0;

    [JsonPropertyName("longitude")]
    public double Longitude { get; set; } = 0.0;
}