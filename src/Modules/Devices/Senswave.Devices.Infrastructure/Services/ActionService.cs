using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Application.Diagnostics;
using Senswave.Devices.Domain.Devices.Factory;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.Services;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;
using Senswave.Integration.DataTransfer.Devices;
using System.Diagnostics;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Infrastructure.Services;

internal sealed class ActionService(
        IWidgetQueryRepository widgetQueryRepository,
        IWidgetService widgetService,
        IDeviceService deviceService,
        IDeviceQueryRepository deviceQueryRepository,
        DeviceTileFactory deviceTileFactory,
        IOperationActionService operationActionService,
        IPublishMessageBus bus,
        DevicesMetrics metrics,
        ILogger<ActionService> logger
        ) : IActionService
{
    public async Task<Result> IncomingActionProcessing(List<Guid> operationIds, CancellationToken cancellationToken)
    {
        logger.LogInformation("Sending update events after processing.");

        await deviceService.DevicePresenceEvent(operationIds, cancellationToken);
        await DeviceTileActionEvent(operationIds, cancellationToken);
        await WidgetActionEvent(operationIds, cancellationToken);

        return Result.Success();
    }

    public Task<Result> TileAction(Guid deviceId, JsonValue value, CancellationToken cancellationToken) =>
        Measure(DeviceActionSource.Tile, () => SendTileAction(deviceId, value, cancellationToken));

    public Task<Result> WidgetAction(Guid widgetId, JsonValue value, CancellationToken cancellationToken) =>
        Measure(DeviceActionSource.Widget, () => SendWidgetAction(widgetId, value, cancellationToken));

    public Task<Result> ExternalAction(Guid operationId, JsonValue value, CancellationToken cancellationToken) =>
        Measure(DeviceActionSource.Automation, () => SendExternalAction(operationId, value, cancellationToken));

    private async Task<Result> Measure(DeviceActionSource source, Func<Task<Result>> action)
    {
        var startedAt = Stopwatch.GetTimestamp();

        var result = await action();

        metrics.RecordActionDuration(source, Stopwatch.GetElapsedTime(startedAt));
        metrics.RecordAction(source, result);

        return result;
    }

    private async Task<Result> SendTileAction(Guid deviceId, JsonValue value, CancellationToken cancellationToken)
    {
        logger.LogDebug("[DeviceId: {DeviceId}] Starting device tile action.", deviceId);

        var presence = await deviceService.IsDevicePresent(deviceId, cancellationToken);

        if (presence.IsFailure)
            return Result.Failure(presence.Errors);

        var assembingResult = await deviceService.PreprocessValueForTileMessage(deviceId, value, cancellationToken);

        if (!assembingResult)
            return Result.Failure(assembingResult.Errors);

        var result = await operationActionService.OperationActionWithEvent(assembingResult.Data.OperationId, assembingResult.Data.Value, cancellationToken);

        if (!result)
        {
            logger.LogError("[DeviceId: {DeviceId}] Failed to send tile message to device.", deviceId);
            return Result.Failure(result.Errors);
        }

        if (result.Data.SendEvents)
        {
            logger.LogInformation("[DeviceId: {DeviceId}] Executing events.",
                deviceId);

            await DeviceTileActionEvent(deviceId, cancellationToken);
            await WidgetActionEvent([assembingResult.Data.OperationId], cancellationToken);
        }

        logger.LogInformation("[DeviceId: {DeviceId}] Device tile action finished.", deviceId);
        return Result.Success();
    }

    private async Task<Result> SendWidgetAction(Guid widgetId, JsonValue value, CancellationToken cancellationToken)
    {
        logger.LogDebug("[WidgetId: {WidgetId}] Starting widget action.", widgetId);

        var presence = await deviceService.IsDevicePresentByWidgetId(widgetId, cancellationToken);

        if (presence.IsFailure)
            return Result<Guid>.Failure(presence.Errors);

        var preprocessingResult = await widgetService.PreprocessValueForWidgetMessage(widgetId, value, cancellationToken);

        if (preprocessingResult.IsFailure)
            return Result<Guid>.Failure(preprocessingResult.Errors);

        var result = await operationActionService
            .OperationActionWithEvent(preprocessingResult.Data.OperationId, preprocessingResult.Data.Value, cancellationToken);

        if (result.IsFailure)
            return Result<Guid>.Failure(result.Errors);

        if (result.Data.SendEvents)
        {
            logger.LogInformation("[WidgetId: {WidgetId}] Executing widget events.",
                widgetId);

            await WidgetActionEvent([preprocessingResult.Data.OperationId], cancellationToken);
            await DeviceTileActionEvent([preprocessingResult.Data.OperationId], cancellationToken);
        }

        logger.LogInformation("[WidgetId: {WidgetId}] Widget action finished.", widgetId);
        return Result.Success();
    }

    private async Task<Result> SendExternalAction(Guid operationId, JsonValue value, CancellationToken cancellationToken)
    {
        logger.LogDebug("[OperationId: {OperationId}] Starting external action.", operationId);

        var presence = await deviceService.IsDevicePresentByOperationId(operationId, cancellationToken);

        if (presence.IsFailure)
            return presence;

        var result = await operationActionService.OperationAction(operationId, value, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogInformation("[OperationId: {OperationId}] External action failed.", operationId);
            return Result<Guid>.Failure(result.Errors);
        }

        if (result.Data.SendEvents)
        {
            logger.LogDebug("[OperationId: {OperationId}] Sending events after external action.", operationId);

            await DeviceTileActionEvent([operationId], cancellationToken);
            await WidgetActionEvent([operationId], cancellationToken);
        }

        logger.LogInformation("[OperationId: {OperationId}] External action finished.", operationId);
        return Result.Success();
    }


    #region DeviceTile

    private async Task DeviceTileActionEvent(List<Guid> operationIds, CancellationToken cancellationToken)
    {
        var devices = await deviceQueryRepository.GetDevicesWithTileByOperations(operationIds, cancellationToken);
        var device = devices.FirstOrDefault(device =>
            deviceTileFactory.Create(device) is { IsSuccess: true } tile &&
            tile.Data.OperationIds.Any(operationIds.Contains));

        if (device is null)
        {
            logger.LogWarning("[OperationIds: {OperationIds}] Failed to find device for operations or operations are not tile action type.",
                string.Join(", ", operationIds));

            return;
        }

        await DeviceTileActionEvent(device.Id, cancellationToken);
    }

    private async Task DeviceTileActionEvent(Guid deviceId, CancellationToken cancellationToken)
    {
        var message = new DeviceTileActionEvent()
        {
            DeviceId = deviceId
        };

        await bus.Publish(message, cancellationToken);
    }

    #endregion

    #region Widgets

    private async Task WidgetActionEvent(List<Guid> operationIds, CancellationToken cancellationToken)
    {
        if (operationIds.Count == 0)
        {
            logger.LogDebug("No operation ids provided for widget action event.");
            return;
        }

        var deviceId = await widgetQueryRepository.GetDeviceIdByOperations(operationIds, cancellationToken);

        if (deviceId == Guid.Empty)
        {
            logger.LogWarning("[OperationIds: {OperationIds}] Failed to find device for operations.", string.Join(", ", operationIds));
            return;
        }

        var widgetIds = await widgetQueryRepository.GetWidgetsByOperationIds(operationIds, cancellationToken);

        var message = new WidgetActionEvent()
        {
            DeviceId = deviceId,
            WidgetIds = widgetIds
        };

        logger.LogInformation("[DeviceId: {DeviceId}] [Count: {Count}] Publishing widget action event for operations.",
            deviceId, operationIds.Count);

        await bus.Publish(message, cancellationToken);
    }

    #endregion

    #region External 

    #endregion
}
