using System.Text.Json.Nodes;

namespace Senswave.TestInfrastructure.TestSetup.Models;

public class PostDashboardRequest
{
    [JsonPropertyName("deviceId")]
    public Guid DeviceId { get; set; } = Guid.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = string.Empty;

    [JsonPropertyName("configuration")]
    public JsonObject Configuration { get; set; } = [];
}