namespace Senswave.Devices.EndTests.Widgets.Action;

public class ActionRequest
{
    [JsonPropertyName("value")]
    public string Value { get; set; } = string.Empty;
}
