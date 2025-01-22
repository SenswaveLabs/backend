using System.Text.Json.Nodes;

namespace Senswave.Devices.EndTests.Models;

public class TileActionRequest
{
    [JsonPropertyName("value")]
    public JsonNode Value { get; set; }
}
