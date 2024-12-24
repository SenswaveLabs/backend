using Senswave.Devices.Domain.Dashboards.Entities;

namespace Senswave.Devices.Domain.Dashboards.Repositories;

public interface IDashboardsQueryRespository
{
    Task<List<Dashboard>> GetDashboards(Guid deviceId, CancellationToken cancellation);
    Task<Dashboard?> GetDashboard(Guid dashboardId, CancellationToken cancellation);
    Task<bool> NameIsUsed(Guid deviceId, string dashboardName, CancellationToken cancellationToken);
    Task<Dashboard?> GetDashboardWithWidgetsTracked(Guid dashboardId, CancellationToken cancellationToken);
    Task<Guid> GetDeviceIdByDashboardId(Guid dashboardId, CancellationToken cancellationToken);
    Task<int> CountDashboardsByDevice(Guid deviceId, CancellationToken cancellationToken);
}
