using Senswave.Devices.Domain.Devices.TileTypes.Base;

namespace Senswave.Devices.Domain.Devices.TileTypes.Slider;

public sealed class SliderDeviceTileConfiguration : BaseDeviceTileConfiguration
{
    [JsonPropertyName("step")]
    public double Step { get; init; } = 1;

    [JsonPropertyName("unit")]
    public string Unit { get; init; } = string.Empty;
}
