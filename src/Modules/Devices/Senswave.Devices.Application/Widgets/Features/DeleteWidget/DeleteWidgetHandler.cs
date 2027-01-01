using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;
using Senswave.Integration.Devices.Events;

namespace Senswave.Devices.Application.Widgets.Features.DeleteWidget;

public class DeleteWidgetHandler(
    TimeProvider timeProvider,
    IWidgetAccessService accessService,
    IWidgetQueryRepository queryRepository,
    IDeviceContentService contentService,
    ILogger<DeleteWidgetHandler> logger,
    IPublishMessageBus messageBus) : ICommandHandler<DeleteWidgetCommand>
{
    public async Task<Result> Handle(DeleteWidgetCommand request, CancellationToken cancellationToken)
    {
        var canManage = await accessService.CanManage(request.OwnerId, request.WidgetId, cancellationToken);

        if (!canManage)
        {
            logger.LogWarning("[WidgetId: {WidgetId}] User does not have access to delete the widget.",
                request.WidgetId);
            return Result.Failure(canManage.Errors);
        }

        var deviceId = await queryRepository.GetDeviceIdByWidgetId(request.WidgetId, cancellationToken);

        if (deviceId == Guid.Empty)
        {
            logger.LogWarning("[WidgetId: {WidgetId}] Widget not found before deletion.", request.WidgetId);
            return Result.Failure(DeleteWidgetErrors.WidgetNotFound);
        }

        var removal = await contentService.RemoveWidget(deviceId, request.WidgetId, cancellationToken);

        if (removal.IsFailure)
        {
            logger.LogWarning("[WidgetId: {WidgetId}] Failed to delete widget.",
                request.WidgetId);
            return Result.Failure(removal.Errors);
        }

        logger.LogInformation("[WidgetId: {WidgetId}] Widget deleted successfully.",
            request.WidgetId);

        var occurredAtUtc = timeProvider.GetUtcNow().UtcDateTime;

        await messageBus.Publish(new DeviceConfigurationChangedEvent
        {
            OccurredAtUtc = occurredAtUtc,
            DeviceId = deviceId,
            WidgetId = request.WidgetId,
            ChangeType = DeviceConfigurationChangeType.Widgets,
            Change = DeviceChangeKind.Deleted
        }, cancellationToken);

        foreach (var dashboardId in removal.Data.ChangedDashboardIds)
        {
            await messageBus.Publish(new DeviceConfigurationChangedEvent
            {
                OccurredAtUtc = occurredAtUtc,
                DeviceId = deviceId,
                DashboardId = dashboardId,
                ChangeType = DeviceConfigurationChangeType.Dashboards,
                Change = DeviceChangeKind.Updated
            }, cancellationToken);
        }

        return Result.Success();
    }
}
