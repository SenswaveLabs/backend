using Senswave.Devices.Api.Dashboards.Contracts.GetDashboards;

namespace Senswave.Devices.Api.Dashboards.Features.GetDashboards;

public class DashboardListDto
{
    public IEnumerable<DashboardListItemDto> Items { get; set; } = [];
}
