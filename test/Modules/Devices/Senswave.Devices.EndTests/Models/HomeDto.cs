namespace Senswave.Devices.EndTests.Models;

internal class HomeDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }
}
