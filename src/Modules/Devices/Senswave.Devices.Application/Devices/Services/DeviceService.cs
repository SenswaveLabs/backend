using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Extensions;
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
        {
            logger.LogWarning("[Device: {deviceId}] Device not found.", deviceId);
            return Result<DisplayDeviceModel>.Failure(FailedToFindDevice);
        }

        var interpreted = await Interpret(device);

        logger.LogInformation("[Device: {deviceId}] Successfully interpreted device tile.", deviceId);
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

                var lastValueResult = device.Tile.Operation!.GetLatestValue();

                if (lastValueResult.IsSuccess)
                {
                    model.Tile.Value = lastValueResult.Data!.Value;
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

    public async Task<Result<JsonValue>> Assemble(Guid deviceId, JsonValue value, CancellationToken cancellationToken)
    {
        try
        {
            var device = await devicesQueryRepository.GetDeviceWithTile(deviceId, cancellationToken);

            if (device is null)
            {
                logger.LogWarning("[Device: {deviceId}] Device was removed.", deviceId);
                return Result<JsonValue>.Failure(DeviceWasRemoved);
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
                        var reverseValue = !lastValue.Value
                            .GetValue<bool>();

                        var jsonValue = JsonValue.Create(reverseValue);

                        logger.LogWarning("[Device: {deviceId}] No value provided for switch tile, using last value: {lastValue}.", deviceId, lastValue.Value);
                        return Result<JsonValue>.Success(jsonValue);
                    }
                    else
                    {
                        var jsonValue = JsonValue.Create(true);
                        logger.LogWarning("[Device: {deviceId}] No last value found for switch tile, defaulting to true.", deviceId);
                        return Result<JsonValue>.Success(jsonValue);
                    }
                }

                return Result<JsonValue>.Success(value);
            }

            logger.LogWarning("[Device: {deviceId}] Unsupported device tile type: {tileType}.", deviceId, device.Tile.Type);
            return Result<JsonValue>.Failure(Error.Failure("InvalidDeviceTileType"));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Device: {deviceId}] Failed to calculate device tile value.", deviceId);
            return Result<JsonValue>.Failure(FailedToCaluclateValueToInvokeOperation);
        }
    }
}
