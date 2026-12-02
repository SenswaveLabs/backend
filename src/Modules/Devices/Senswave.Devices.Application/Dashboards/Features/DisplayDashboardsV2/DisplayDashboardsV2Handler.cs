using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.Domain.Dashboards.Factories;
using System.Text.Json.Nodes;
using Senswave.Devices.Domain.Devices.Services;

namespace Senswave.Devices.Application.Dashboards.Features.DisplayDashboardsV2;

internal sealed class DisplayDashboardsV2Handler(
    IDeviceAccessService accessService,
    IDashboardsQueryRespository repository,
    DashboardFactory dashboardFactory) : IQueryHandler<DisplayDashboardsV2Query, DashboardsV2Model>
{
    public async Task<Result<DashboardsV2Model>> Handle(DisplayDashboardsV2Query request, CancellationToken cancellationToken)
    {
        var canDisplay = await accessService.CanDisplay(request.UserId, request.DeviceId, cancellationToken);
        if (!canDisplay)
            return Result<DashboardsV2Model>.Failure(canDisplay.Errors);

        var dashboards = (await repository.GetDashboards(request.DeviceId, cancellationToken))
            .OrderBy(dashboard => dashboard.Name).ThenBy(dashboard => dashboard.Id).ToList();
        var canManage = await accessService.CanManage(request.UserId, request.DeviceId, cancellationToken);
        var isOwner = await accessService.IsOwner(request.UserId, request.DeviceId, cancellationToken);
        var page = dashboards.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToList();
        var items = new List<DashboardV2Model>();
        foreach (var dashboard in page)
        {
            var calculatedWidgets = new JsonArray();
            var display = await dashboardFactory.Create(dashboard.Id, cancellationToken);
            if (display.IsSuccess)
            {
                var displayModel = await display.Data.ToDisplay(cancellationToken);
                if (displayModel.IsSuccess)
                    calculatedWidgets = displayModel.Data.Configuration["calculatedWidgets"]?.AsArray() ?? [];
            }

            items.Add(new DashboardV2Model
            {
                Id = dashboard.Id,
                Name = dashboard.Name,
                Icon = dashboard.Icon,
                Type = dashboard.Type,
                Rows = dashboard.Configuration["rows"]?.GetValue<int>() ?? 0,
                Columns = dashboard.Configuration["columns"]?.GetValue<int>() ?? 0,
                PositionedWidgets = dashboard.Configuration["positionedWidgets"]?.AsArray() ?? [],
                CalculatedWidgets = calculatedWidgets
            });
        }

        return Result<DashboardsV2Model>.Success(new DashboardsV2Model
        {
            Items = items,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = dashboards.Count,
            CanManage = canManage.IsSuccess,
            IsOwner = isOwner.IsSuccess
        });
    }
}
