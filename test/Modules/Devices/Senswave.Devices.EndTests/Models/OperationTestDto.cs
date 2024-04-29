namespace Senswave.Devices.EndTests.Models;

public class OperationTestDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; }
    
    [JsonPropertyName("type")]
    public string Type { get; set; }
    
    [JsonPropertyName("value")]
    public string Value { get; set; }
    
    [JsonPropertyName("processedAtUtc")]
    public DateTime ProcessedAtUtc { get; set; }
}