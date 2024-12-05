namespace Senswave.Devices.EndTests.Devices.TileAction;

public class TileActionRequest
{
    [JsonPropertyName("value")]
    public string Value { get; set; } = string.Empty;
}
