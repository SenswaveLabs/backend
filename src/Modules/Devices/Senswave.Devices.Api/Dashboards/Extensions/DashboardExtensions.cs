using Senswave.Devices.Api.Dashboards.Features.GetDashboards;
using Senswave.Devices.Api.Dashboards.Features.PatchDashboard;
using Senswave.Devices.Api.Dashboards.Features.PostDashboard;
using Senswave.Devices.Api.Dashboards.Features.Shared;
using Senswave.Devices.Application.Dashboards.Features.PatchDashboard;
using Senswave.Devices.Application.Dashboards.Features.PostDashboard;
using Senswave.Devices.Domain.Dashboards.Entities;

namespace Senswave.Devices.Api.Dashboards.Extensions;

internal static class DashboardExtensions
{
    public static DashboardListItemDto ToListDto(this Dashboard dashboard) => new()
    {
        Id = dashboard.Id,
        Name = dashboard.Bar.Name,
        Icon = dashboard.Bar.Icon
    };

    public static DashboardDTO ToDto(this Dashboard dashboard) => new()
    {
        Id = dashboard.Id,
        Name = dashboard.Bar.Name,
        Icon = dashboard.Bar.Icon,
        Columns = dashboard.Layout.Columns,
        Rows = dashboard.Layout.Rows
    };

    public static PostDashboardCommand ToCommand(this CreateDashboardRequest dto, Guid ownerId) => new()
    {
        UserId = ownerId,
        DeviceId = dto.DeviceId,

        Name = dto.Name,
        Icon = dto.Icon,

        Columns = dto.Columns,
        Rows = dto.Rows
    };

    public static PatchDashboardCommand ToCommand(this PatchDashboardDto dto, Guid userId, Guid dashboardId) => new()
    {
        DashboardId = dashboardId,
        UserId = userId,
        Name = dto.Name,
        Icon = dto.Icon,
    };
}
