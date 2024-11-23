using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Types.Switch;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Application.Devices.Services;

internal class DeviceTileInterpreter(ILogger<DeviceTileInterpreter> logger)
{
    #region Errors

    public Error UnsupportedDeviceTileType = Error.Failure("UnsupportedDeviceTileType");

    #endregion

    public Result<JsonObject> Interper(Device device)
    {
        try
        {
            if (device.Tile.Type == DeviceTileType.None)
                return Result<JsonObject>.Success(new());

            if (device.Tile.Type == DeviceTileType.Switch)
            {
                var lastValue = device.Tile.Operation?
                    .OperationValues
                    .OrderByDescending(x => x.ProcessedAtUtc)
                    .FirstOrDefault()?.Value ?? string.Empty;

                var state = lastValue switch
                {
                    "true" => SwitchTileState.On,
                    _ => SwitchTileState.Off
                };

                var data = new JsonObject()
                {
                    ["State"] = state.FromSwitchTileState()
                };

                return Result<JsonObject>.Success(data);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while assembling device tile data.");
        }

        return Result<JsonObject>.Failure([UnsupportedDeviceTileType]);
    }
}
