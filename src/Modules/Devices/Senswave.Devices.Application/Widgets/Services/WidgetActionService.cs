using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Application.Devices.Services;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.Widgets.Factory;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;
using Senswave.Integration.DataTransfer.Action;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Application.Widgets.Services;

public class WidgetActionService(
    WidgetFactory factory,
    IWidgetQueryRepository repository,
    IOperationActionService operationService,
    IPublishMessageBus bus,
    ILogger<DeviceActionService> logger) : IWidgetActionService
{
    public async Task<Result> Action(Guid widgetId, JsonValue value, CancellationToken cancellationToken)
    {
        var widget = await factory.Create(widgetId, cancellationToken);

        if (widget.IsFailure)
            return Result.Failure(widget.Errors);

        var preprocessingResult = widget.Data
            .PreprocessAction(value);

        if (preprocessingResult.IsFailure)
            return Result.Failure(preprocessingResult.Errors);

        var result = await operationService
            .AssembleMessageAndSendToDeviceWithEvent(widget.Data.OperationId, preprocessingResult.Data, cancellationToken);

        if (result)
        {
            var widgetsIds = await repository.GetWidgetsByOperationId(widget.Data.OperationId, cancellationToken);

            var message = new WidgetActionEvent()
            {
                DeviceId = widget.Data.DeviceId,
                WidgetIds = widgetsIds
            };

            await bus.Publish(message, cancellationToken);

            return Result.Success();
        }

        logger.LogError("[Widget: {widgetId}] Failed to send message with widget.", widgetId);
        return Result.Failure(result.Errors);
    }

    public async Task WidgetActionEvent(List<Guid> operationIds, CancellationToken cancellationToken)
    {
        if (operationIds.Count == 0)
            return;

        var deviceId = await repository.GetDeviceIdByOperations(operationIds, cancellationToken);

        if (deviceId == Guid.Empty)
            return;

        var widgetIds = await repository.GetWidgetsByOperationIds(operationIds, cancellationToken);

        var message = new WidgetActionEvent()
        {
            DeviceId = deviceId,
            WidgetIds = widgetIds
        };

        await bus.Publish(message, cancellationToken);
    }
}
