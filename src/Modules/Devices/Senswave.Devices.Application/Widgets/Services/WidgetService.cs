using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Application.Devices.Services;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.Widgets.Services;
using Senswave.Integration.DataTransfer.Action;

namespace Senswave.Devices.Application.Widgets.Services;

public class WidgetService(
    IWidgetValueAssembler assembler,
    IOperationService operationService,
    IPublishMessageBus bus,
    ILogger<DeviceTileService> logger) : IWidgetService
{
    public async Task<Result> Action(Guid deviceId, Guid widgetId, Guid operationId, string value, CancellationToken cancellationToken)
    {
        var assemblingResult = await assembler.AssembleValue(widgetId, value, cancellationToken);

        if (assemblingResult.IsFailure)
        {
            logger.LogError("[Widget: {widgetId}] Failed to assemble widget value.", widgetId);
            return Result.Failure(assemblingResult.Errors);
        }

        var result = await operationService.AssembleMessageAndSendToDeviceWithProcessedEvent(operationId, assemblingResult.Data, cancellationToken);

        if (result)
        {
            // TODO: verify if deviceId is not null
            // TODO: Interpret current widget parameters? 
            var message = new WidgetActionEvent()
            {
                DeviceId = deviceId,
                WidgetId = widgetId,
                Value = result.Data.Value
            };

            await bus.Publish(message, cancellationToken);
            return Result.Success();
        }

        logger.LogError("[Widget: {widgetId}] Failed to send message with widget.", widgetId);
        return Result.Failure(result.Errors);
    }
}
