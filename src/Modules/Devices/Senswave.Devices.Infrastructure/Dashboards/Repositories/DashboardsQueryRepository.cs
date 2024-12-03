using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;

namespace Senswave.Devices.Infrastructure.Dashboards.Repositories;

internal class DashboardsQueryRepository(DevicesContext context) : IDashboardsQueryRespository
{
    public Task<List<Dashboard>> GetDashboards(Guid deviceId, CancellationToken cancellation) => context.Dashboards
        .Where(x => x.Device.Id == deviceId)
        .AsNoTracking()
        .ToListAsync(cancellation);

    public Task<Dashboard?> GetFullDashboard(Guid dashboardId, CancellationToken cancellation)  => context.Dashboards
        .Where(x => x.Id == dashboardId)
        .Include(x => x.Device)
        .Include(x => x.Widgets)
        .ThenInclude(x => x.Operation)
        .ThenInclude(x => x.OperationValues)
        .AsNoTracking()
        .FirstOrDefaultAsync(cancellation);

    public async Task<bool> IsDashboardExists(Guid deviceId, string dashboardName, CancellationToken cancellationToken)
    {
        var dashboard = await context.Dashboards
            .FirstOrDefaultAsync(x => x.Device.Id == deviceId && x.Bar.Name == dashboardName,
                                                              cancellationToken);
        return dashboard != null;
    }

    public Task<Dashboard?> GetDashboardWithWidgets(Guid dashboardId, CancellationToken cancellationToken) => context.Dashboards
            .Include(x => x.Widgets)
            .Include(x => x.Device)
            .FirstOrDefaultAsync(x => x.Id == dashboardId, cancellationToken);

    public Task<Dashboard?> GetDashboardWithWidgetsTracked(Guid dashboardId, CancellationToken cancellationToken) => context.Dashboards
            .Include(x => x.Widgets)
            .Include(x => x.Device)
            .FirstOrDefaultAsync(x => x.Id == dashboardId, cancellationToken);

    public Task<bool> UserHasAccessToDashboard(Guid userId, Guid dashboardId, CancellationToken cancellationToken) => context.Dashboards
        .Where(x => x.Device.OwnerId == userId)
        .AnyAsync(x => x.Id == dashboardId, cancellationToken);
}
