namespace Senswave.Devices.EndTests.Models;

public class OperationResponseDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; } = Guid.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("homeId")]
    public Guid HomeId { get; set; } = Guid.Empty;
}