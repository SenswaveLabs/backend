using Senswave.Devices.Domain.Dashboards.Factories;
using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.Domain.Dashboards.Services;
using Senswave.Devices.Domain.Dashboards.Types.Gird;

namespace Senswave.Devices.Application.Dashboards.Features.SetWidgetOnDashboard;

public class SetWidgetOnDashboardHandler(
    IDashboardsQueryRespository queryRespository,
    IDashboardCommandRepository commandRepository,
    IDashboardAccessService accessService,
    DashboardFactory dashboardFactory) : ICommandHandler<SetWidgetOnDashboardCommand>
{
    public async Task<Result> Handle(SetWidgetOnDashboardCommand request, CancellationToken cancellationToken)
    {
        var access = await accessService.CanManage(request.UserId, request.DashboardId, cancellationToken);

        if (access.IsFailure) 
            return Result.Failure(access.Errors);

        var widgetExists = await queryRespository.WidgetExists(request.WidgetId, cancellationToken);

        if (!widgetExists)
            return Result.Failure(SetWidgetOnDashboardErrors.WidgetNotFound);

        var validDeviceMembership = await queryRespository.ValidateDeviceMembership(request.WidgetId, request.DashboardId, cancellationToken);

        if (!validDeviceMembership)
            return Result.Failure(SetWidgetOnDashboardErrors.InvalidDeviceMembership);

        //TODO: Redis Lock

        var dashboardResult = await dashboardFactory.Create(request.DashboardId, cancellationToken);

        if (dashboardResult.IsFailure)
            return Result.Failure(dashboardResult.Errors);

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
            return Result.Failure(validationResult.Errors);

        var dashboard = dashboardResult.Data.ToDashboard();

        var updateResult = await commandRepository.UpdateDashboard(dashboard, cancellationToken);

        if (updateResult.IsFailure)
            return Result.Failure(updateResult.Errors);

        return Result.Success();
    }
}
