using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Application.Devices.Services;

public sealed class DeviceTileInterpreter(
    IDeviceQueryRepository repository,
    ILogger<DeviceTileInterpreter> logger) : IDeviceTileInterpreter
{
    #region Errors

    public Error UnsupportedDeviceTileType = Error.Failure("UnsupportedDeviceTileType");
    public Error FailedToFindDevice = Error.Failure("FailedToFindDevice");

    #endregion

    public async Task<Result<DisplayDeviceModel>> Interpret(Guid deviceId, CancellationToken cancellationToken)
    {
        var device = await repository.GetDeviceWithTile(deviceId, cancellationToken);

        if (device is null)
            return Result<DisplayDeviceModel>.Failure(FailedToFindDevice);

        var interpreted = await Interpret(device);

        return Result<DisplayDeviceModel>.Success(interpreted);
    }

    public Task<DisplayDeviceModel> Interpret(Device device)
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

        try
        {
            if (device.Tile.Type == DeviceTileType.None)
                return Task.FromResult(model);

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

                return Task.FromResult(model);
            }

            model.Type = DeviceTileType.Invalid;
            return Task.FromResult(model);
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "[Device: {deviceId}]Error while assembling device tile data.", device.Id); 
            model.Type = DeviceTileType.Invalid;
            return Task.FromResult(model);
        }
    }
}
