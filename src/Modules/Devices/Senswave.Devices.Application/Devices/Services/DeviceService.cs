using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Types.Boolean;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Application.Devices.Services;

public sealed class DeviceService(
    IDeviceQueryRepository devicesQueryRepository,
    ILogger<DeviceService> logger) : IDeviceService
{
    #region Errors

    public Error UnsupportedDeviceTileType = Error.Failure("UnsupportedDeviceTileType");
    public Error FailedToFindDevice = Error.Failure("FailedToFindDevice");


    private readonly Error FailedToCaluclateValueToInvokeOperation = Error.Failure("FailedToCaluclateValueToInvokeOperation");
    private readonly Error DeviceWasRemoved = Error.Failure("DeviceWasRemoved");

    #endregion

    public async Task<Result<DisplayDeviceModel>> Interpret(Guid deviceId, CancellationToken cancellationToken)
    {
        var device = await devicesQueryRepository.GetDeviceWithTile(deviceId, cancellationToken);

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

            Tile = new()
            {
                Type = device.Tile.Type
            },

            CreatedAtUtc = device.CreatedAtUtc,
            UpdatedAtUtc = device.UpdatedAtUtc
        };

        try
        {
            if (device.Tile.Type == DeviceTileType.Switch)
            {

                if (device.Tile.Operation!.Values.Count > 0)
                {
                    var lastValue = device.Tile.Operation!
                        .Values
                        .OrderByDescending(x => x.ProcessedAtUtc)
                        .FirstOrDefault();

                    model.Tile.Value = lastValue!.Value;
                }

                return Task.FromResult(model);
            }

            if (device.Tile.Type == DeviceTileType.Default)
                return Task.FromResult(model);
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "[Device: {deviceId}] Error while assembling device tile data.", device.Id); 

        }

        model.Tile.Type = DeviceTileType.Invalid;
        return Task.FromResult(model);
    }

    public async Task<Result<JsonNode>> Assemble(Guid deviceId, JsonNode value, CancellationToken cancellationToken)
    {
        try
        {
            var device = await devicesQueryRepository.GetDeviceWithTile(deviceId, cancellationToken);

            if (device is null)
            {
                logger.LogWarning("[Device: {deviceId}] Device was removed.", deviceId);
                return Result<JsonNode>.Failure(DeviceWasRemoved);
            }

            if (device.Tile.Type == DeviceTileType.Switch)
            {
                if (value.GetValueKind() == JsonValueKind.String && value.GetValue<string>() == string.Empty)
                {
                    var lastValue = device.Tile.Operation!.Values
                        .OrderByDescending(x => x.ProcessedAtUtc)
                        .FirstOrDefault();

                    if (lastValue is not null)
                    {
                        var jsonObiect = new JsonObject
                        {
                            ["value"] = !lastValue.Value.GetValue<bool>()
                        };

                        return Result<JsonNode>.Success(jsonObiect["value"]!);
                    }
                    else
                    {
                        var jsonObiect = new JsonObject
                        {
                            ["value"] = true
                        };

                        return Result<JsonNode>.Success(jsonObiect["value"]!);
                    }
                }

                return Result<JsonNode>.Success(value);
            }

            return Result<JsonNode>.Failure(Error.Failure("InvalidDeviceTileType"));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Device: {deviceId}] Failed to calculate device tile value.", deviceId);
            return Result<JsonNode>.Failure(FailedToCaluclateValueToInvokeOperation);
        }
    }
}
