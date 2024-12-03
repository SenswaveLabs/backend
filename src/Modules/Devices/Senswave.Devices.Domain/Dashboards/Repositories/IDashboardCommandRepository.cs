using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Dashboards.Entities;

namespace Senswave.Devices.Domain.Dashboards.Repositories;

public interface IDashboardCommandRepository
{
    Task SaveDashboard(Dashboard dashboard, CancellationToken cancellationToken);
    Task UploadDashboard(Dashboard dashboard, CancellationToken cancellationToken);
    Task<Result> DeleteDashboardWithWidgets(Guid dashboardId, CancellationToken cancellationToken);
}