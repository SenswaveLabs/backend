using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.Domain.Dashboards.Services;
using Senswave.Integration.Devices.Events;

namespace Senswave.Devices.Application.Dashboards.Features.DeleteDashboard;

public class DeleteDashboardHandler(
    TimeProvider timeProvider,
    IDashboardAccessService accessService,
    IDashboardCommandRepository commandRepository,
    ILogger<DeleteDashboardHandler> logger,
    IPublishMessageBus messageBus) : ICommandHandler<DeleteDashboardCommand>
{
    public async Task<Result> Handle(DeleteDashboardCommand request, CancellationToken cancellationToken)
    {
        var canManage = await accessService.CanManage(request.UserId, request.DashboardId, cancellationToken);

        if (!canManage)
            return Result<Dashboard>.Failure(canManage.Errors);

        var dashboard = await commandRepository.GetDashboard(request.DashboardId, cancellationToken);

        var result = await commandRepository.DeleteDashboard(request.DashboardId, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogError("[UserId: {UserId}] [DashboardId: {DashboardId}] Failed to delete dashboard.", request.UserId, request.DashboardId);
            return Result.Failure(result.Errors);
        }

        logger.LogInformation("[UserId: {UserId}] [DashboardId: {DashboardId}] Dashboard deleted successfully.", request.UserId, request.DashboardId);
        if (dashboard is not null)
        {
            await messageBus.Publish(new DeviceConfigurationChangedEvent
            {
                OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
                DeviceId = dashboard.DeviceId,
                DashboardId = dashboard.Id,
                ChangeType = DeviceConfigurationChangeType.Dashboards,
                Change = DeviceChangeKind.Deleted
            }, cancellationToken);
        }
        return Result.Success();
    }
}
