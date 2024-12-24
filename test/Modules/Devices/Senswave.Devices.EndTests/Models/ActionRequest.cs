namespace Senswave.Devices.EndTests.Models;

public class ActionRequest
{
    [JsonPropertyName("value")]
    public string Value { get; set; } = string.Empty;
}
