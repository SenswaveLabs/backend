using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;
using Senswave.Integration.Devices.Events;

namespace Senswave.Devices.Application.Widgets.Features.DeleteWidget;

public class DeleteWidgetHandler(
    TimeProvider timeProvider,
    IWidgetAccessService accessService,
    IWidgetCommandRepository commandRepository,
    ILogger<DeleteWidgetHandler> logger,
    IPublishMessageBus messageBus) : ICommandHandler<DeleteWidgetCommand>
{
    public async Task<Result> Handle(DeleteWidgetCommand request, CancellationToken cancellationToken)
    {
        var isOwner = await accessService.CanManage(request.OwnerId, request.WidgetId, cancellationToken);

        if (!isOwner)
        {
            logger.LogWarning("[User: {userId}] [Widget: {widgetId}] User does not have access to delete the widget.",
                request.OwnerId,
                request.WidgetId);
            return Result.Failure(DeleteWidgetErrors.NoAccess);
        }

        var widget = await commandRepository.GetWidget(request.WidgetId, cancellationToken);

        if (widget?.Operation is null)
        {
            logger.LogWarning("[Widget: {widgetId}] Widget not found before deletion.", request.WidgetId);
            return Result.Failure(DeleteWidgetErrors.FailedToRemoveWidget);
        }

        var result = await commandRepository.DeleteWidget(request.WidgetId, cancellationToken);

        if (!result)
        {
            logger.LogError("[Widget: {widgetId}] Failed to delete widget.",
                request.WidgetId);
            return Result.Failure(DeleteWidgetErrors.FailedToRemoveWidget, result.Errors);
        }

        logger.LogInformation("[Widget: {widgetId}] Widget deleted successfully.",
            request.WidgetId);
        await messageBus.Publish(new DeviceConfigurationChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            DeviceId = widget.Operation.DeviceId,
            WidgetId = widget.Id,
            ChangeType = DeviceConfigurationChangeType.Widgets,
            Change = DeviceChangeKind.Deleted
        }, cancellationToken);
        return Result.Success();
    }
}
