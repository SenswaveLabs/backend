using Senswave.Devices.Domain.Dashboards.Entities;

namespace Senswave.Devices.Domain.Dashboards.Repositories;

public interface IDashboardCommandRepository
{
    Task SaveDashboard(Dashboard dashboard, CancellationToken cancellationToken);
}