using Senswave.Devices.Domain.Dashboards.Entities;

namespace Senswave.Devices.Application.Dashboards.Features.DisplayDashboard;

public class DisplayDashboardQuery : IQuery<Dashboard>
{
    public Guid UserId { get; set; }
    public Guid DashboardId { get; set; }
}
