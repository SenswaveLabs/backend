using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.Services;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Services;
using System.Text.Json.Nodes;

// TODO:
// Update ActionEndpoints to return whats needed and if send events further
// Action service needs to react properly
// Add Test for operation, widget, device tile not sending event 
// Persistence should always send event

namespace Senswave.Devices.Application.Services;

internal class ActionService(
    IOperationActionService operationActionService,
    IWidgetActionService widgetActionService,
    IDeviceActionService deviceActionService,
    IDeviceService deviceService,
    ILogger<ActionService> logger
    ) : IActionService
{
    public async Task<Result> SendEventsByOperationIds(List<Guid> operationIds, CancellationToken cancellationToken)
    {
        logger.LogInformation("Sending update events after processing.");

        await deviceService.DevicePresenceEvent(operationIds, cancellationToken);
        await deviceActionService.DeviceTileActionEvent(operationIds, cancellationToken);
        await widgetActionService.WidgetActionEvent(operationIds, cancellationToken);

        return Result.Success();
    }

    public async Task<Result> TileAction(Guid deviceId, Guid operationId, JsonValue value, CancellationToken cancellationToken)
    {
        logger.LogDebug("[Device: {deviceId}][Operation: {operationId}] Starting device tile action.", deviceId, operationId);

        var presence = await deviceService.IsDevicePresent(deviceId, cancellationToken);

        if (presence.IsFailure)
            return presence;

        var result = await deviceActionService.TileAction(deviceId, operationId, value, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogError("[Device: {deviceId}][Operation: {operationId}] Device tile action failed.", deviceId, operationId);
            return result;
        }

        await widgetActionService.WidgetActionEvent([operationId], cancellationToken);

        logger.LogInformation("[Device: {deviceId}][Operation: {operationId}] Device tile action finished.", deviceId, operationId);
        return Result.Success();
    }

    public async Task<Result> WidgetAction(Guid widgetId, JsonValue value, CancellationToken cancellationToken)
    {
        logger.LogDebug("[Widget: {widgetId}] Starting widget action.", widgetId);

        var presence = await deviceService.IsDevicePresentByWidgetId(widgetId, cancellationToken);

        if (presence.IsFailure)
            return presence;

        var result = await widgetActionService.WidgetAction(widgetId, value, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogInformation("[Widget: {widgetId}] Widget action failed.", widgetId);
            return result;
        }

        await deviceActionService.DeviceTileActionEvent([result.Data], cancellationToken);

        logger.LogInformation("[Widget: {widgetId} Widget action finished.", widgetId);
        return Result.Success();
    }

    public async Task<Result> ExternalAction(Guid operationId, JsonValue value, CancellationToken cancellationToken)
    {
        logger.LogDebug("[Operation: {operationId}] Starting external action.", operationId);

        var presence = await deviceService.IsDevicePresentByOperationId(operationId, cancellationToken);

        if (presence.IsFailure)
            return presence;

        var result = await operationActionService.OperationAction(operationId, value, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogInformation("[Operation: {operationId}] External action failed.", operationId);
            return result;
        }

        await deviceActionService.DeviceTileActionEvent([operationId], cancellationToken);
        await widgetActionService.WidgetActionEvent([operationId], cancellationToken);

        logger.LogInformation("[Operation: {operationId}] External action finished.", operationId);
        return Result.Success();
    }
}
