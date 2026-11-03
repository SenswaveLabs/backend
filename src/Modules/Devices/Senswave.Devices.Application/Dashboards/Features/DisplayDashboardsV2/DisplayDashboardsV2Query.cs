namespace Senswave.Devices.Application.Dashboards.Features.DisplayDashboardsV2;

public sealed class DisplayDashboardsV2Query : IQuery<DashboardsV2Model>
{
    public Guid UserId { get; init; }
    public Guid DeviceId { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
