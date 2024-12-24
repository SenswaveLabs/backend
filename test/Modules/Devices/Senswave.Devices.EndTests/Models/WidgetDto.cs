namespace Senswave.Devices.EndTests.Models;

internal class WidgetDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("operation")]
    public OperationDto Operation { get; set; }
}
