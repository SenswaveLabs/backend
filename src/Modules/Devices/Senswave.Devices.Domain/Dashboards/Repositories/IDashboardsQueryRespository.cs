using Senswave.Devices.Domain.Dashboards.Entities;

namespace Senswave.Devices.Domain.Dashboards.Repositories;

public interface IDashboardsQueryRespository
{
    Task<List<Dashboard>> GetDashboards(Guid deviceId, CancellationToken cancellation);
    Task<Dashboard?> GetFullDashboard(Guid dashboardId, CancellationToken cancellation);
    Task<bool> IsDashboardExists(Guid deviceId, string dashboardName, CancellationToken cancellationToken);
    Task<Dashboard?> GetDashboardWithWidgets(Guid dashboardId, CancellationToken cancellationToken);
    
    Task<Dashboard?> GetDashboardWithWidgetsTracked(Guid dashboardId, CancellationToken cancellationToken);
    Task<bool> UserHasAccessToDashboard(Guid userId, Guid dashboardId, CancellationToken cancellationToken);
}
