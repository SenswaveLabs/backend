namespace Senswave.Devices.EndTests.DevicesTests.GetDevices;

public class DeviceListItemDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    [JsonPropertyName("icon")]
    public string Icon { get; set; } = string.Empty;

    [JsonPropertyName("roomId")]
    public Guid? RoomId { get; set; }

    [JsonPropertyName("tile")]
    public DeviceTileListDto Tile { get; set; } = new();
}

public class DeviceTileListDto
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("operation")]
    public OperationDto? Operation { get; set; }
}

public class OperationDto
{
    [JsonPropertyName("operationId")]
    public Guid OperationId { get; set; } = Guid.Empty;
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;
    [JsonPropertyName("value")]
    public string Value { get; set; } = string.Empty;
}