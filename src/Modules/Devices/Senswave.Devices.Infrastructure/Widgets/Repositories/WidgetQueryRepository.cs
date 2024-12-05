using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.ShareDevices.Enums;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Repositories;

namespace Senswave.Devices.Infrastructure.Widgets.Repositories;

internal class WidgetQueryRepository(DevicesContext context) : IWidgetQueryRepository
{
    public Task<List<Widget>> GetWidgets(Guid dashboardId, CancellationToken cancellationToken) => context.Widgets
        .Where(x => x.Dashboard.Id == dashboardId)
        .Include(x => x.Operation)
            .ThenInclude(x => x.OperationValues)
        .AsNoTracking()
        .ToListAsync(cancellationToken);

    public Task<Widget?> GetWidget(Guid widgetId, CancellationToken cancellationToken) => context.Widgets
        .Where(x => x.Id == widgetId)
        .Include(x => x.Dashboard)
        .Include(x => x.Operation)
            .ThenInclude(x => x.OperationValues)
        .AsNoTracking()
        .FirstOrDefaultAsync(cancellationToken);

    public Task<List<Guid>> GetWidgetsByOperationId(Guid operationId, CancellationToken cancellationToken) => context.Widgets
        .Where(x => x.Operation.Id == operationId)
        .AsNoTracking()
        .Select(x => x.Id)
        .ToListAsync(cancellationToken);

    public Task<Guid> GetDeviceIdByOperations(List<Guid> operationIds, CancellationToken cancellationToken) => context.Operations
        .Where(x => operationIds.Contains(x.Id))
        .AsNoTracking()
        .Select(x => x.Device.Id)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<List<Guid>> GetWidgetsByOperationIds(List<Guid> operationIds, CancellationToken cancellationToken) => context.Widgets
        .Where(x => operationIds.Contains(x.Operation.Id))
        .AsNoTracking()
        .Select(x => x.Id)
        .ToListAsync(cancellationToken);

    public Task<Guid> GetDeviceIdByWidgetId(Guid widgetId, CancellationToken cancellationToken) => context.Widgets
        .Where(x => x.Id == widgetId)
        .AsNoTracking()
        .Select(x => x.Operation.Device.Id)
        .FirstOrDefaultAsync(cancellationToken);
}