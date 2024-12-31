using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Dashboards.Entities;

namespace Senswave.Devices.Api.Dashboards.Features.DisplayDashboards;

internal static class DisplayDashboardsExtensions
{
    internal static DisplayDashboardsResponse ToResponse(this Result<List<Dashboard>> result) => new()
    {
        Items = result.Data.Select(x => x.ToDto()).ToList()
    };

    public static DashboardDto ToDto(this Dashboard dashboard) => new()
    {
        Id = dashboard.Id,
        Name = dashboard.Bar.Name,
        Icon = dashboard.Bar.Icon
    };
}
