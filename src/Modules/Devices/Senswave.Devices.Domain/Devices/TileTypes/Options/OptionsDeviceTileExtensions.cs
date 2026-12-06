using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Operations.Types;

namespace Senswave.Devices.Domain.Devices.TileTypes.Options;

internal static class OptionsDeviceTileExtensions
{
    internal static OptionsDeviceTile ToOptionsDeviceTile(this DeviceTile tile, IOperation operation) =>
        new(tile, new OptionsDeviceTileConfiguration(), operation);
}
