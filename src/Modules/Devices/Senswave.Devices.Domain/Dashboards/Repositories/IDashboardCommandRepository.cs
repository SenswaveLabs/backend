using Senswave.Devices.Domain.Dashboards.Entities;

namespace Senswave.Devices.Domain.Dashboards.Repositories;

public interface IDashboardCommandRepository
{
    Task SaveDashboard(Dashboard dashboard, CancellationToken cancellationToken);
    Task UploadDashboard(Dashboard dashboard, CancellationToken cancellationToken);
    Task DeleteDashboardWithWidgets(Dashboard dashboard, CancellationToken cancellationToken);
}