using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Services;
using Senswave.Devices.Domain.Widgets.Services;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Application.Services;

internal class ActionService(
    IWidgetActionService widgetActionService,
    IDeviceActionService deviceActionService,
    IDeviceService deviceService,
    ILogger<ActionService> logger
    ) : IActionService
{
    public async Task<Result> SendEventsByOperationIds(List<Guid> operationIds, CancellationToken cancellationToken)
    {
        logger.LogInformation("Sending update events after processing.");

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

        logger.LogInformation("[Widget: {widgetId}] Starting widget action.", widgetId);
        return Result.Success();
    }
}
