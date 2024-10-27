namespace Senswave.Devices.EndTests.DevicesTests.GetDevices;

public class DeviceListItemDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    [JsonPropertyName("icon")]
    public string Icon { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;
    [JsonPropertyName("data")]
    public string Data { get; set; } = string.Empty;
    [JsonPropertyName("roomId")]
    public Guid? RoomId { get; set; }
}
