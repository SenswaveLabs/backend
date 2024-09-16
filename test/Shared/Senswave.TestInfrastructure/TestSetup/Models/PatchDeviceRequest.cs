namespace Senswave.TestInfrastructure.TestSetup.Models;

public class PatchDeviceRequest
{
    [JsonPropertyName("homeId")]
    public Guid? HomeId { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("icon")]
    public string? Icon { get; set; }
    
    [JsonPropertyName("roomId")]
    public Guid? RoomId { get; set; }
}