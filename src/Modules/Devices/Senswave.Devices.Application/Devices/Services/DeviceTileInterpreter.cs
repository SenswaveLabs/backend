using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.Services;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Application.Devices.Services;

public sealed class DeviceTileInterpreter(ILogger<DeviceTileInterpreter> logger) : IDeviceTileInterpreter
{
    #region Errors

    public Error UnsupportedDeviceTileType = Error.Failure("UnsupportedDeviceTileType");

    #endregion

    //TODO: Split to sperate caless when more tiles
    public Task<Result<DisplayDeviceModel>> Interprete(Device device)
    {
        try
        {
            var model = new DisplayDeviceModel
            {
                Id = device.Id,
                RoomId = device.RoomReferenceId,
                Name = device.Name,
                Icon = device.Icon,
                Type = device.Tile.Type,
                Display = [],
                CreatedAtUtc = device.CreatedAtUtc,
                UpdatedAtUtc = device.UpdatedAtUtc
            };

            if (device.Tile.Type == DeviceTileType.None)
                return Task.FromResult(Result<DisplayDeviceModel>.Success(model));

            if (device.Tile.Type == DeviceTileType.Switch)
            {
                var lastValue = device.Tile.Operation?
                    .OperationValues
                    .OrderByDescending(x => x.ProcessedAtUtc)
                    .FirstOrDefault()?.Value ?? string.Empty;

                var state = lastValue == "true" ? "true" : "false";

                model.Display = new JsonObject()
                {
                    ["current"] = state
                };

                return Task.FromResult(Result<DisplayDeviceModel>.Success(model));
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while assembling device tile data.");
        }

        return Task.FromResult(Result<DisplayDeviceModel>.Failure([UnsupportedDeviceTileType]));
    }
}
