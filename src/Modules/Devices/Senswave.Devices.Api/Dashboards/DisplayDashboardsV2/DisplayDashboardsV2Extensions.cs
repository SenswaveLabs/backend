using Senswave.Abstractions.Resulting;
using Senswave.Devices.Application.Dashboards.Features.DisplayDashboardsV2;
using Senswave.Devices.Domain.Dashboards.Extensions;

namespace Senswave.Devices.Api.Dashboards.DisplayDashboardsV2;

internal static class DisplayDashboardsV2Extensions
{
    internal static DisplayDashboardsV2Response ToResponse(this Result<DashboardsV2Model> result) => result.Data.ToResponse();

    internal static DisplayDashboardsV2Response ToResponse(this DashboardsV2Model model) => new()
    {
        Items = [.. model.Items.Select(x => x.ToDto())],
        Page = model.Page,
        PageSize = model.PageSize,
        TotalCount = model.TotalCount,
        Permissions = new ManagementPermissionsDto { Manages = model.CanManage, Owns = model.IsOwner }
    };

    internal static DashboardV2Dto ToDto(this DashboardV2Model dashboard) => new()
    {
        Id = dashboard.Id,
        Name = dashboard.Name,
        Icon = dashboard.Icon,
        Type = dashboard.Type.FromDashboardType(),
        Rows = dashboard.Rows,
        Columns = dashboard.Columns,
        PositionedWidgets = dashboard.PositionedWidgets,
        CalculatedWidgets = dashboard.CalculatedWidgets
    };
}
