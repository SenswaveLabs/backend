using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Devices.Types.Switch;
using System.Text.Json;

namespace Senswave.Devices.Application.Devices.Services;

public class DeviceTileDataAssembler(ILogger<DeviceTileDataAssembler> logger) : IDeviceTileDataAssembler
{
    #region Errors

    public Error UnsupportedDeviceTileType = Error.Failure("UnsupportedDeviceTileType");

    #endregion

    public Result<string> Assemble(Device device)
    {
        try
        {
            if (device.Tile.Type == DeviceTileType.None)
                return Result<string>.Success("{}");

            if (device.Tile.Type == DeviceTileType.Switch)
            {
                var lastValue = device.Tile.Operation?
                    .OperationValues
                    .OrderByDescending(x => x.ProcessedAtUtc)
                    .FirstOrDefault()?.Value ?? string.Empty;

                var state = lastValue switch
                {
                    "true" => SwitchTileState.On,
                    "false" => SwitchTileState.Off,
                    _ => SwitchTileState.Unknown
                };

                var data = new SwitchTileData()
                {
                    State = state.FromSwitchTileState()
                };

                var stringData = JsonSerializer.Serialize(data);

                return Result<string>.Success(stringData);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while assembling device tile data.");
        }

        return Result<string>.Failure([UnsupportedDeviceTileType]);
    }
}
