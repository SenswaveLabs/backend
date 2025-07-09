using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Services;
using Senswave.Devices.Domain.Widgets.Services;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Application.Services;

internal class ActionService(
    IWidgetActionService widgetService,
    IDeviceActionService deviceService,
    ILogger<ActionService> logger
    ) : IActionService
{
    public async Task<Result> SendEventsByOperationIds(List<Guid> operationIds, CancellationToken cancellationToken)
    {
        logger.LogInformation("Sending update events after processing.");

        await deviceService.DeviceTileActionEvent(operationIds, cancellationToken);
        await widgetService.WidgetActionEvent(operationIds, cancellationToken);

        return Result.Success();
    }

    public async Task<Result> TileAction(Guid deviceId, Guid operationId, JsonValue value, CancellationToken cancellationToken)
    {
        logger.LogInformation("[Device: {deviceId}][Operation: {operationId}] Starting device tile action.", deviceId, operationId);

        var result = await deviceService.TileAction(deviceId, operationId, value, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogError("[Device: {deviceId}][Operation: {operationId}] Device tile action failed.", deviceId, operationId);
            return result;
        }

        await widgetService.WidgetActionEvent([operationId], cancellationToken);

        logger.LogInformation("[Device: {deviceId}][Operation: {operationId}] Device tile action finished.", deviceId, operationId);
        return Result.Success();
    }

    public async Task<Result> WidgetAction(Guid widgetId, JsonValue value, CancellationToken cancellationToken)
    {
        logger.LogInformation("[Widget: {widgetId}] Starting widget action.", widgetId);

        var result = await widgetService.WidgetAction(widgetId, value, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogInformation("[Widget: {widgetId}] Widget action failed.", widgetId);
            return result;
        }

        await deviceService.DeviceTileActionEvent([result.Data], cancellationToken);

        logger.LogInformation("[Widget: {widgetId}] Starting widget action.", widgetId);
        return Result.Success();
    }
}
