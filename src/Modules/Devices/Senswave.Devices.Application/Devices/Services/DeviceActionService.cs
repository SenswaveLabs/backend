using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Integration.DataTransfer.Devices;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Application.Devices.Services;

public sealed class DeviceActionService(
    IDeviceQueryRepository repository,
    IDeviceService deviceService,
    IOperationActionService operationService,
    IPublishMessageBus bus,
    ILogger<DeviceActionService> logger) : IDeviceActionService
{
    public async Task<Result> TileAction(Guid deviceId, Guid operationId, JsonValue value, CancellationToken cancellationToken)
    {
        var assembingResult = await deviceService.Assemble(deviceId, value, cancellationToken);

        if (!assembingResult)
        {
            logger.LogError("[Device: {deviceId}][Operation: {operationId}] Failed to assemble device.", deviceId, operationId);
            return Result.Failure(assembingResult.Errors);
        }

        var result = await operationService.OperationActionWithEvent(operationId, assembingResult.Data, cancellationToken);

        if (!result)
        {
            logger.LogError("[Device: {deviceId}][Operation: {operationId}] Failed to send message to device.", deviceId, operationId);
            return Result.Failure(result.Errors);
        }

        if (!result.Data.SendEvents)
        {
            logger.LogInformation("[Device: {deviceId}] Successfully executed tile action without events.",
                deviceId);

            return result;
        }

        await PublishEvent(deviceId, cancellationToken);

        logger.LogInformation("[Device: {deviceId}][Operation: {operationId}] Successfully sent message to device.",
            deviceId, operationId);

        return Result.Success();
    }

    public async Task DeviceTileActionEvent(List<Guid> operationIds, CancellationToken cancellationToken)
    {
        if (operationIds.Count == 0)
        {
            logger.LogDebug("DeviceTileActionEvent called with empty operation IDs list.");
            return;
        }

        var device = await repository.GetDeviceByOperationsIfTileOperationAction(operationIds, cancellationToken);

        if (device is null)
        {
            logger.LogWarning("[Operations: {operationIds}] Failed to find device for operations or operations are not tile action type.",
                string.Join(", ", operationIds));
            return;
        }

        await PublishEvent(device.Id, cancellationToken);
    }

    private Task PublishEvent(Guid deviceId, CancellationToken cancellationToken)
    {
        var message = new DeviceTileActionEvent()
        {
            DeviceId = deviceId
        };

        logger.LogInformation("[Device: {deviceId}] Publishing device tile action event.", deviceId);

        return bus.Publish(message, cancellationToken);
    }
}
