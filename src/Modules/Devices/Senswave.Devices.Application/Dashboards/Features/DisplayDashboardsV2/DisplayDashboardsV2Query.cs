using Senswave.Devices.Domain.Dashboards.Entities;

namespace Senswave.Devices.Application.Dashboards.Features.DisplayDashboardsV2;

public sealed class DisplayDashboardsV2Query : IQuery<List<Dashboard>>
{
    public Guid UserId { get; init; }
    public Guid DeviceId { get; init; }
}
