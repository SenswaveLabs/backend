using Senswave.Devices.Domain.Devices.TileTypes.Base;

namespace Senswave.Devices.Domain.Devices.TileTypes.Display;

public class DisplayDeviceTileConfiguration : BaseDeviceTileConfiguration
{
    [JsonPropertyName("unit")]
    public string Unit { get; init; } = string.Empty;

    [JsonPropertyName("precision")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Precision { get; init; }

    [JsonPropertyName("label")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Label { get; init; }

    [JsonPropertyName("readings")]
    public List<DisplayDeviceTileReading> Readings { get; init; } = [];
}

public sealed class DisplayDeviceTileReading
{
    [JsonPropertyName("operationId")]
    public Guid OperationId { get; init; }

    [JsonPropertyName("label")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Label { get; init; }

    [JsonPropertyName("unit")]
    public string Unit { get; init; } = string.Empty;
}
