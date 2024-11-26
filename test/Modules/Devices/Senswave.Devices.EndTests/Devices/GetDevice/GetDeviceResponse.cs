namespace Senswave.Devices.EndTests.DevicesTests.GetDevice;

public class GetDeviceResponse
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("name")]
    public string Name { get; set; }
    
    [JsonPropertyName("icon")]
    public string Icon { get; set; }
    
    [JsonPropertyName("tile")]
    public DeviceTileResponse Tile { get; set; }
    
    [JsonPropertyName("roomId")]
    public Guid? RoomId { get; set; }
}