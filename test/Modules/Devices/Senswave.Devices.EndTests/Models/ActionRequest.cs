using System.Text.Json.Nodes;

namespace Senswave.Devices.EndTests.Models;

public class ActionRequest
{
    [JsonPropertyName("value")]
    public JsonNode Value { get; set; } = JsonValue.Create(true);
}
