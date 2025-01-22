using System.Text.Json.Nodes;

namespace Senswave.TestInfrastructure.TestSetup.Models;

public class PostOperationRequest
{
    [JsonPropertyName("deviceId")]
    public Guid DeviceId { get; set; } = Guid.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("configuration")]
    public JsonObject Configuration { get; set; } = [];

    [JsonPropertyName("topic")]
    public string Topic { get; set; } = string.Empty;
}