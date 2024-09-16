namespace Senswave.TestInfrastructure.TestSetup.Models;

public class PostDeviceRequest
{
    [JsonPropertyName("homeId")]
    public Guid HomeId { get; set; } = Guid.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = string.Empty;
    
    [JsonPropertyName("roomId")]
    public Guid? RoomId { get; set; }
}