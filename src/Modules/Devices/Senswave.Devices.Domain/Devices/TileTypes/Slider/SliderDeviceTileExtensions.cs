using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Operations.Types;
using System.Text.Json;

namespace Senswave.Devices.Domain.Devices.TileTypes.Slider;

internal static class SliderDeviceTileExtensions
{
    internal static SliderDeviceTile ToSliderDeviceTile(this DeviceTile tile, IOperation operation)
    {
        var configuration = JsonSerializer.Deserialize<SliderDeviceTileConfiguration>(tile.Configuration, JsonSerializerOptions.Web)
            ?? new SliderDeviceTileConfiguration();

        return new SliderDeviceTile(tile, configuration, operation);
    }
}
