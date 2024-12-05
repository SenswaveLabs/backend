using Senswave.Devices.Domain.Dashboards.Services;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;

namespace Senswave.Devices.Application.Widgets.Services;

public class WidgetAccessService(
    IWidgetQueryRepository repository,
    IDashboardAccessService dashboardAccessService,
    IDeviceAccessService deviceAccessService) : IWidgetAccessService
{
    #region Errors

    private readonly Error WidgetNotFound = Error.NotFound("WidgetNotFound");

    #endregion

    public async Task<Result> CanAct(Guid userId, Guid widgetId, CancellationToken cancellationToken)
    {
        var deviceId = await repository.GetDeviceIdByWidgetId(widgetId, cancellationToken);

        if (deviceId == default)
            return Result.Failure(WidgetNotFound);

        return await deviceAccessService.CanAct(userId, deviceId, cancellationToken);
    }

    public async Task<Result> CanDisplay(Guid userId, Guid widgetId, CancellationToken cancellationToken)
    {
        var deviceId = await repository.GetDeviceIdByWidgetId(widgetId, cancellationToken);

        if (deviceId == default)
            return Result.Failure(WidgetNotFound);

        return await deviceAccessService.CanDisplay(userId, deviceId, cancellationToken);
    }

    public Task<Result> CanDisplayDashboard(Guid userId, Guid dashboardId, CancellationToken cancellationToken)
        => dashboardAccessService.CanDisplay(userId, dashboardId, cancellationToken);

    public async Task<Result> CanManage(Guid userId, Guid widgetId, CancellationToken cancellationToken)
    {
        var deviceId = await repository.GetDeviceIdByWidgetId(widgetId, cancellationToken);

        if (deviceId == default)
            return Result.Failure(WidgetNotFound);

        return await deviceAccessService.CanManage(userId, deviceId, cancellationToken);
    }

    public Task<Result> CanManageDashboard(Guid userId, Guid dashboardId, CancellationToken cancellationToken) 
        => dashboardAccessService.CanManage(userId, dashboardId, cancellationToken);

    public async Task<Result> IsOwner(Guid userId, Guid widgetId, CancellationToken cancellationToken)
    {
        var deviceId = await repository.GetDeviceIdByWidgetId(widgetId, cancellationToken);

        if (deviceId == default)
            return Result.Failure(WidgetNotFound);

        return await deviceAccessService.IsOwner(userId, deviceId, cancellationToken);
    }
}
