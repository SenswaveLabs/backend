using Senswave.Devices.Api.Dashboards.Contracts.GetDashboards;
using Senswave.Devices.Api.Dashboards.Contracts.GetWidget;
using Senswave.Devices.Api.Dashboards.Contracts.PatchDashboard;
using Senswave.Devices.Api.Dashboards.Contracts.PostDashboard;
using Senswave.Devices.Api.Dashboards.Contracts.PostWidget;
using Senswave.Devices.Api.Dashboards.Contracts.Shared;
using Senswave.Devices.Application.Dashboards.Features.PatchDashboard;
using Senswave.Devices.Application.Dashboards.Features.PostDashboard;
using Senswave.Devices.Application.Dashboards.Features.PostWidget;
using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.ValueObjects;
using Senswave.Devices.Domain.Enums;
using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Api.Dashboards.Extensions;

internal static class DashboardExtensions
{
    public static DashboardListItemDTO ToListDto(this Dashboard dashboard)
    {
        return new DashboardListItemDTO
        {
            Id = dashboard.Id,
            Name = dashboard.Bar.Name,
            Icon = dashboard.Bar.Icon
        };
    }

    public static DashboardDTO ToDto(this Dashboard dashboard)
    {
        var widgetDtos = dashboard.Widgets
            .Select(x => x.ToDto())
            .ToList();

        return new DashboardDTO
        {
            Id = dashboard.Id,
            Name = dashboard.Bar.Name,
            Icon = dashboard.Bar.Icon,
            Columns = dashboard.Layout.Columns,
            Rows = dashboard.Layout.Rows,
            Widgets = widgetDtos
        };
    }
    
    public static PostDashboardCommand ToCommand(this PostDashboardDto dto, Guid ownerId)
    {
        return new PostDashboardCommand
        {
            OwnerId = ownerId,
            DeviceId = dto.DeviceId,

            Name = dto.Name,
            Icon = dto.Icon,

            Columns = dto.Columns
        };
    }
    public static PatchDashboardCommand ToCommand(this PatchDashboardDto dto, Guid userId, Guid dashboardId)
        => new PatchDashboardCommand
        {
            DashboardId = dashboardId,
            OwnerId = userId,

            DeviceId = dto.DeviceId,
            Name = dto.Name,
            Icon = dto.Icon,

            Columns = dto.Columns
        };

}
