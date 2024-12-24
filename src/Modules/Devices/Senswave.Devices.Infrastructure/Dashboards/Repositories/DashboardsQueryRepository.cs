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

    public Task<Dashboard?> GetDashboard(Guid dashboardId, CancellationToken cancellation) => context.Dashboards
        .Where(x => x.Id == dashboardId)
        .AsNoTracking()
        .FirstOrDefaultAsync(cancellation);

    public async Task<bool> NameIsUsed(Guid deviceId, string dashboardName, CancellationToken cancellationToken) => await context.Dashboards
        .Where(x => x.Device.Id == deviceId)
        .Where(x => x.Bar.Name == dashboardName)
        .AsNoTracking()
        .AnyAsync(cancellationToken);

    public Task<Dashboard?> GetDashboardWithWidgetsTracked(Guid dashboardId, CancellationToken cancellationToken) => context.Dashboards
        .Include(x => x.Widgets)
        .Include(x => x.Device)
        .AsNoTracking()
        .FirstOrDefaultAsync(x => x.Id == dashboardId, cancellationToken);

    public Task<Guid> GetDeviceIdByDashboardId(Guid dashboardId, CancellationToken cancellationToken) => context.Dashboards
        .Where(x => x.Id == dashboardId)
        .Include(x => x.Device)
        .AsNoTracking()
        .Select(x => x.DeviceId)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<int> CountDashboardsByDevice(Guid deviceId, CancellationToken cancellationToken) => context.Dashboards
        .Where(x => x.DeviceId == deviceId)
        .CountAsync(cancellationToken);
}
