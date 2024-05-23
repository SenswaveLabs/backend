using Senswave.Devices.Domain.Dashboards.Entities;

namespace Senswave.Devices.Domain.Dashboards.Repositories;

public interface IDashboardsQueryRespository
{
    Task<List<Dashboard>> GetDashboards(Guid userId, Guid deviceId, CancellationToken cancellation);
    Task<Dashboard?> GetFullDashboard(Guid userId, Guid dashboardId, CancellationToken cancellation);
    Task<bool> IsDashboardExists(Guid userId, Guid deviceId, string dashboardName, CancellationToken cancellationToken);
    Task<Dashboard?> GetDashboardWithWidgets(Guid userId, Guid dashboardId, CancellationToken cancellationToken);
    
    Task<Dashboard?> GetDashboardWithWidgetsTracked(Guid userId, Guid dashboardId, CancellationToken cancellationToken);
}
