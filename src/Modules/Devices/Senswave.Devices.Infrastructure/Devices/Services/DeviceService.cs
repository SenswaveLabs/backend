using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Infrastructure.Devices.Errors;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Factory;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Integration.DataTransfer.Devices;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Infrastructure.Devices.Services;

public sealed class DeviceService(
    OperationFactory operationFactory,
    DeviceFactory deviceFactory,
    IPublishMessageBus bus,
    IDeviceQueryRepository devicesQueryRepository,
    ILogger<DeviceService> logger) : IDeviceService
{
    public async Task<Result> IsDevicePresentByWidgetId(Guid widgetId, CancellationToken cancellationToken)
    {
        var deviceId = await devicesQueryRepository.GetDeviceIdByWidgetId(widgetId, cancellationToken);

        if (deviceId == Guid.Empty)
        {
            logger.LogCritical("[WidgetId: {WidgetId}] Device was not found for widget.", widgetId);
            return Result<DisplayDeviceModel>.Failure(DeviceServiceErrors.FailedToFindDevice);
        }

        return await IsDevicePresent(deviceId, cancellationToken);
    }

    public async Task<Result> IsDevicePresentByOperationId(Guid operationId, CancellationToken cancellationToken)
    {
        var deviceId = await devicesQueryRepository.GetDeviceIdByOperationId(operationId, cancellationToken);

        if (deviceId == Guid.Empty)
        {
            logger.LogCritical("[OperationId: {OperationId}] Device was not found for operation.", operationId);
            return Result<DisplayDeviceModel>.Failure(DeviceServiceErrors.FailedToFindDevice);
        }

        return await IsDevicePresent(deviceId, cancellationToken);
    }

    public async Task<Result> IsDevicePresent(Guid deviceId, CancellationToken cancellationToken)
    {
        var device = await devicesQueryRepository.GetDeviceForOnlineStatus(deviceId, cancellationToken);

        if (device is null)
        {
            logger.LogCritical("[DeviceId: {DeviceId}] Device was not found.", deviceId);
            return Result<DisplayDeviceModel>.Failure(DeviceServiceErrors.FailedToFindDevice);
        }

        return await IsDevicePresent(device);
    }

    private async Task<Result> IsDevicePresent(Device device)
    {
        if (device.Presence.OperationId is null || device.Presence.Operation is null)
        {
            logger.LogInformation("[DeviceId: {DeviceId}] Device has no presence operation, treating it as present.", device.Id);
            return Result.Success();
        }

        var operation = operationFactory.Create(device.Presence.Operation);

        if (operation.IsFailure)
        {
            logger.LogError("[DeviceId: {DeviceId}] Failed to create operation for device presence.", device.Id);
            return Result<DisplayDeviceModel>.Failure(DeviceServiceErrors.FailedToCreateOperationForDevicePresence);
        }

        var currentValueResult = await operation.Data.GetCurrentValue();

        if (currentValueResult.IsSuccess && currentValueResult.Data.Value.GetValueKind() == JsonValueKind.True)
        {
            logger.LogInformation("[DeviceId: {DeviceId}] Device is present.", device.Id);
            return Result.Success();
        }

        logger.LogInformation("[DeviceId: {DeviceId}] Device is not present.", device.Id);
        return Result.Failure(DeviceServiceErrors.DeviceIsNotPresent);
    }

    public async Task<Result<DisplayDeviceModel>> Interpret(Guid deviceId, CancellationToken cancellationToken)
    {
        var deviceResult = await deviceFactory.Create(deviceId, cancellationToken);

        if (deviceResult.IsFailure)
        {
            logger.LogWarning("[DeviceId: {DeviceId}] Device not found.", deviceId);
            return Result<DisplayDeviceModel>.Failure(DeviceServiceErrors.FailedToFindDevice);
        }

        logger.LogInformation("[DeviceId: {DeviceId}] Successfully interpreted device.", deviceId);
        return await deviceResult.Data.ToDisplay();
    }

    public async Task<Result<DisplayDeviceModel>> Interpret(Device device)
    {
        var deviceResult = deviceFactory.Create(device);

        if (deviceResult.IsFailure)
        {
            logger.LogError("[DeviceId: {DeviceId}] Unsupported tile type, returning invalid.", device.Id);
            return Result<DisplayDeviceModel>.Success(new DisplayDeviceModel
            {
                Id = device.Id,
                RoomId = device.RoomReferenceId,
                Name = device.Name,
                Icon = device.Icon,
                Tile = new() { Type = DeviceTileType.Invalid },
                Error = deviceResult.Errors.FirstOrDefault(),
                CreatedAtUtc = device.CreatedAtUtc,
                UpdatedAtUtc = device.UpdatedAtUtc
            });
        }

        return await deviceResult.Data.ToDisplay();
    }

    public async Task<Result<DeviceTileMessageModel>> PreprocessValueForTileMessage(Guid deviceId, JsonValue value, CancellationToken cancellationToken)
    {
        var deviceResult = await deviceFactory.Create(deviceId, cancellationToken);

        if (deviceResult.IsFailure)
        {
            logger.LogWarning("[DeviceId: {DeviceId}] Device not found.", deviceId);
            return Result<DeviceTileMessageModel>.Failure(DeviceServiceErrors.FailedToFindDevice);
        }

        return await deviceResult.Data.Tile.Preprocess(value);
    }

    public async Task DevicePresenceEvent(List<Guid> operationIds, CancellationToken cancellationToken)
    {
        if (operationIds.Count == 0)
        {
            logger.LogDebug("Device presence event called with empty list of operation ids.");
            return;
        }

        var device = await devicesQueryRepository.GetDeviceIdByOperationIds(operationIds, cancellationToken);

        if (device is null)
        {
            logger.LogWarning("[OperationIds: {OperationIds}] Failed to find device for operations or operations are not used in device presence.",
                string.Join(", ", operationIds));
            return;
        }

        var message = new DevicePresenceEvent()
        {
            DeviceId = device.Id
        };

        logger.LogInformation("[DeviceId: {DeviceId}] Publishing device presence event.", device.Id);

        await bus.Publish(message, cancellationToken);
    }
}
