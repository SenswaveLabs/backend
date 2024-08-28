using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;

namespace Senswave.Devices.Infrastructure.Dashboards.Repositories;

internal class DashboardCommandRepository(DevicesContext context): IDashboardCommandRepository
{
    public async Task SaveDashboard(Dashboard dashboard, CancellationToken cancellationToken)
    {
        await context.Dashboards.AddAsync(dashboard, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
    
    public async Task UploadDashboard(Dashboard dashboard, CancellationToken cancellationToken)
    {
        context.Dashboards.Update(dashboard);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteDashboardWithWidgets(Dashboard dashboard, CancellationToken cancellationToken)
    {
        context.Widgets.RemoveRange(dashboard.Widgets);
        context.Dashboards.Remove(dashboard);
        await context.SaveChangesAsync(cancellationToken);
    }
}