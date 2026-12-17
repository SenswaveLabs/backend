using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Types;
using System.Text.Json;

namespace Senswave.Devices.Domain.Devices.TileTypes.Display;

internal static class DisplayDeviceTileExtensions
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    internal static DisplayDeviceTile ToDisplayDeviceTile(
        this DeviceTile tile, IOperation operation, ILogger<IDeviceTile> logger, IList<Operation> operations)
    {
        var configuration = JsonSerializer.Deserialize<DisplayDeviceTileConfiguration>(tile.Configuration, Options)
            ?? new DisplayDeviceTileConfiguration();

        return new DisplayDeviceTile(tile, configuration, operation, logger, operations);
    }
}
