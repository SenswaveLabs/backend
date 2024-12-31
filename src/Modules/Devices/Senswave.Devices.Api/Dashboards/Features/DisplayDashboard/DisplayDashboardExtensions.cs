using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Dashboards.Entities;

namespace Senswave.Devices.Api.Dashboards.Features.DisplayDashboard;

internal static class DisplayDashboardExtensions
{
    public static DisplayDashboardResponse ToResponse(this Result<Dashboard> result) => new()
    {
        Id = result.Data.Id,
        Name = result.Data.Bar.Name,
        Icon = result.Data.Bar.Icon,
        Columns = result.Data.Layout.Columns,
        Rows = result.Data.Layout.Rows
    };
}
