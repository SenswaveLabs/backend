using Senswave.Devices.Domain.Services;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;

namespace Senswave.Devices.Application.Widgets.Features.DeleteWidgetV2;

public class DeleteWidgetV2Handler(
    IWidgetAccessService accessService,
    IWidgetCommandRepository commandRepository,
    IDeleteEventsPublisher eventsPublisher,
    ILogger<DeleteWidgetV2Handler> logger) : ICommandHandler<DeleteWidgetV2Command>
{
    public async Task<Result> Handle(DeleteWidgetV2Command request, CancellationToken cancellationToken)
    {
        var canManage = await accessService.CanManage(request.UserId, request.WidgetId, cancellationToken);

        if (canManage.IsFailure)
        {
            logger.LogWarning("[User: {userId}] [Widget: {widgetId}] User cannot delete the widget.",
                request.UserId,
                request.WidgetId);
            return Result.Failure(canManage.Errors);
        }

        var deleted = await commandRepository.DeleteWidgetWithPositions(request.WidgetId, cancellationToken);

        if (deleted.IsFailure)
        {
            logger.LogError("[User: {userId}] [Widget: {widgetId}] Failed to delete widget.",
                request.UserId,
                request.WidgetId);
            return Result.Failure(deleted.Errors);
        }

        logger.LogInformation("[User: {userId}] [Widget: {widgetId}] Widget deleted and removed from {count} dashboards.",
            request.UserId,
            request.WidgetId,
            deleted.Data.ChangedDashboardIds.Count);

        await eventsPublisher.WidgetDeleted(deleted.Data, cancellationToken);
        return Result.Success();
    }
}
