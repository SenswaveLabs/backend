using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Application.Devices.Services;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.Widgets.Factory;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;
using Senswave.Integration.DataTransfer.Devices;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Application.Widgets.Services;

public class WidgetActionService(
    WidgetFactory factory,
    IWidgetQueryRepository repository,
    IOperationActionService operationService,
    IPublishMessageBus bus,
    ILogger<DeviceActionService> logger) : IWidgetActionService
{
    public async Task<Result<Guid>> WidgetAction(
        Guid widgetId, 
        JsonValue value, 
        CancellationToken cancellationToken)
    {
        var widget = await factory.Create(widgetId, cancellationToken);

        if (widget.IsFailure)
        {
            logger.LogCritical("[Widget: {widgetId}] Failed to create widget.", widgetId);
            return Result<Guid>.Failure(widget.Errors);
        }

        var preprocessingResult = widget.Data
            .PreprocessAction(value);

        if (preprocessingResult.IsFailure)
        {
            logger.LogError("[Widget: {widgetId}] Failed to preprocess value for widget.", widgetId);
            return Result<Guid>.Failure(preprocessingResult.Errors);
        }

        var result = await operationService
            .OperationActionWithEvent(widget.Data.OperationId, preprocessingResult.Data, cancellationToken);

        if (!result)
        {
            logger.LogError("[Widget: {widgetId}] Failed to send message with widget.", widgetId);
            return Result<Guid>.Failure(result.Errors);
        }

        if (!result.Data.SendEvents)
        {
            logger.LogInformation("[Widget: {widgetId}] Successfully executed widget action without events.",
                widgetId);

            return Result<Guid>.Success(widget.Data.OperationId);
        }

        await SendEvent(widget.Data.DeviceId, [widget.Data.OperationId], cancellationToken);

        return Result<Guid>.Success(widget.Data.OperationId);
    }

    public async Task WidgetActionEvent(List<Guid> operationIds, CancellationToken cancellationToken)
    {
        if (operationIds.Count == 0)
        {
            logger.LogDebug("No operation Ids provided for widget action event.");
            return;
        }

        var deviceId = await repository.GetDeviceIdByOperations(operationIds, cancellationToken);

        if (deviceId == Guid.Empty)
        {
            logger.LogError("Failed to find device for operations: {operationIds}", string.Join(", ", operationIds));
            return;
        }

        await SendEvent(deviceId, operationIds, cancellationToken);
    }

    public async Task SendEvent(Guid deviceId, List<Guid> operationIds, CancellationToken cancellationToken)
    {
        var widgetIds = await repository.GetWidgetsByOperationIds(operationIds, cancellationToken);

        var message = new WidgetActionEvent()
        {
            DeviceId = deviceId,
            WidgetIds = widgetIds
        };

        logger.LogInformation("[Device: {deviceId}] Publishing widget action event for {Count} operations.",
            deviceId, operationIds.Count);

        await bus.Publish(message, cancellationToken);
    }
}
