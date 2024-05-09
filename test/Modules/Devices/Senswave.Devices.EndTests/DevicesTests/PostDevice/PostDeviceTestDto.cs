namespace Senswave.Devices.EndTests.DevicesTests.PostDevice;

public class PostDeviceTestDto
{
    [JsonPropertyName("homeId")]
    public Guid HomeId { get; set; } = Guid.Empty;
    
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = string.Empty;
}