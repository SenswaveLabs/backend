using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;
using Senswave.Integration.Devices.Events;

namespace Senswave.Devices.Application.Widgets.Features.State;

public class StateHandler(
    TimeProvider timeProvider,
    IWidgetAccessService accessService,
    IWidgetCommandRepository repository,
    ILogger<StateHandler> logger,
    IPublishMessageBus messageBus) : ICommandHandler<StateCommand>
{
    public async Task<Result> Handle(StateCommand request, CancellationToken cancellationToken)
    {
        var hasAccess = await accessService.CanManage(
            request.UserId,
            request.WidgetId,
            cancellationToken);

        if (!hasAccess)
        {
            logger.LogWarning("[UserId: {UserId}] [WidgetId: {WidgetId}] User has no access to change the widget state or widget not found.",
                request.UserId,
                request.WidgetId);

            return hasAccess;
        }

        var widget = await repository.GetWidget(request.WidgetId, cancellationToken);

        if (widget is null)
        {
            logger.LogError("[WidgetId: {WidgetId}] Widget not found.",
                request.WidgetId);

            return Result.Failure(StateErrors.WidgetNotFound);
        }

        widget.Enabled = request.Enabled;

        var saveResult = await repository.UpdateWidget(widget, cancellationToken);

        if (saveResult.IsFailure)
        {
            logger.LogError("[WidgetId: {WidgetId}] Failed to update widget.",
                request.WidgetId);

            return Result.Failure(StateErrors.FailedToUpdateWidget, saveResult.Errors);
        }

        logger.LogInformation("[WidgetId: {WidgetId}] Widget state updated successfully.",
            request.WidgetId);
        if (widget.Operation is not null)
        {
            await messageBus.Publish(new DeviceConfigurationChangedEvent
            {
                OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
                DeviceId = widget.Operation.DeviceId,
                WidgetId = widget.Id,
                ChangeType = DeviceConfigurationChangeType.Widgets,
                Change = DeviceChangeKind.Updated
            }, cancellationToken);
        }
        return Result.Success();
    }
}
