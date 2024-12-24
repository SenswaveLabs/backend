namespace Senswave.Devices.EndTests.Models;

public class TileActionRequest
{
    [JsonPropertyName("value")]
    public string Value { get; set; } = string.Empty;
}
