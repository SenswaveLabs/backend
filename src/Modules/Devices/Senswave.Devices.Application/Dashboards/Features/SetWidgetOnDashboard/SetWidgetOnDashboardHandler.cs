using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Dashboards.Factories;
using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.Domain.Dashboards.Services;
using Senswave.Devices.Domain.Dashboards.Types.Gird;
using Senswave.Integration.Devices.Events;

namespace Senswave.Devices.Application.Dashboards.Features.SetWidgetOnDashboard;

public class SetWidgetOnDashboardHandler(
    TimeProvider timeProvider,
    IDashboardsQueryRespository queryRespository,
    IDashboardCommandRepository commandRepository,
    IDashboardAccessService accessService,
    DashboardFactory dashboardFactory,
    ILogger<SetWidgetOnDashboardHandler> logger,
    IPublishMessageBus messageBus) : ICommandHandler<SetWidgetOnDashboardCommand>
{
    public async Task<Result> Handle(SetWidgetOnDashboardCommand request, CancellationToken cancellationToken)
    {
        var access = await accessService.CanManage(request.UserId, request.DashboardId, cancellationToken);

        if (access.IsFailure)
            return Result.Failure(access.Errors);

        var widgetExists = await queryRespository.WidgetExists(request.WidgetId, cancellationToken);

        if (!widgetExists)
        {
            logger.LogWarning("[WidgetId: {WidgetId}] [DashboardId: {DashboardId}] User attempted to set a non-existing widget on dashboard.",
                request.WidgetId,
                request.DashboardId);
            return Result.Failure(SetWidgetOnDashboardErrors.WidgetNotFound);
        }

        var validDeviceMembership = await queryRespository.ValidateDeviceMembership(request.WidgetId, request.DashboardId, cancellationToken);

        if (!validDeviceMembership)
        {
            logger.LogWarning("[WidgetId: {WidgetId}] [DashboardId: {DashboardId}] User attempted to set widget on dashboard without valid device membership.",
                request.WidgetId,
                request.DashboardId);
            return Result.Failure(SetWidgetOnDashboardErrors.InvalidDeviceMembership);
        }

        //TODO: Redis Lock

        var dashboardResult = await dashboardFactory.Create(request.DashboardId, cancellationToken);

        if (dashboardResult.IsFailure)
        {
            logger.LogError("[DashboardId: {DashboardId}] Failed to create dashboard for widget placement.",
                request.DashboardId);
            return Result.Failure(dashboardResult.Errors);
        }

        var positionedWidget = new PositionedWidget
        {
            WidgetId = request.WidgetId,
            Row = request.Row,
            RowSpan = request.RowSpan,
            Column = request.Column,
            ColumnSpan = request.ColumnSpan
        };

        var validationResult = dashboardResult.Data.AddWidget(positionedWidget);

        if (validationResult.IsFailure)
        {
            logger.LogWarning("[WidgetId: {WidgetId}] [DashboardId: {DashboardId}] Failed to add widget to dashboard.",
                request.WidgetId,
                request.DashboardId);
            return Result.Failure(validationResult.Errors);
        }

        var dashboard = dashboardResult.Data.ToDashboard();

        var updateResult = await commandRepository.UpdateDashboard(dashboard, cancellationToken);

        if (updateResult.IsFailure)
        {
            logger.LogError("[DashboardId: {DashboardId}] [WidgetId: {WidgetId}] Failed to update dashboard with widget.",
                request.DashboardId,
                request.WidgetId);
            return Result.Failure(updateResult.Errors);
        }

        logger.LogInformation("[WidgetId: {WidgetId}] [DashboardId: {DashboardId}] Widget set on dashboard successfully.",
            request.WidgetId,
            request.DashboardId);
        {
            await messageBus.Publish(new DeviceConfigurationChangedEvent
            {
                OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
                DeviceId = dashboard.DeviceId,
                DashboardId = dashboard.Id,
                WidgetId = request.WidgetId,
                ChangeType = DeviceConfigurationChangeType.Dashboards,
                Change = DeviceChangeKind.Updated
            }, cancellationToken);
        }
        return Result.Success();
    }
}
