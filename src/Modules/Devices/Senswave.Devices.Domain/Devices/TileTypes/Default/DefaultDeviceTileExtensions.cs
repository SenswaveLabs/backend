using Senswave.Devices.Domain.Devices.Entities;

namespace Senswave.Devices.Domain.Devices.TileTypes.Default;

internal static class DefaultDeviceTileExtensions
{
    internal static DefaultDeviceTile ToDefaultDeviceTile(this DeviceTile tile) => new(tile);
}
