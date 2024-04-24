using Senswave.Devices.Domain.Dashboards.Entities;

namespace Senswave.Devices.Application.Dashboards.Features.GetDashboards;

public class GetDashboardsQuery : IQuery<IList<Dashboard>>
{
    public Guid UserId { get; set; }
    public Guid DeviceId { get; set;}
}
