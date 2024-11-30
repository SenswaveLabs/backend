using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.ShareDevices.Entites;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Repositories;

namespace Senswave.Devices.Infrastructure.Widgets.Repositories;

internal class WidgetQueryRepository(DevicesContext context) : IWidgetQueryRepository
{
    public async Task<List<Widget>> GetWidgets(Guid dashboardId, Guid userId, CancellationToken cancellationToken)
    {
        var widgets = await context.Widgets
            .Where(x => x.Dashboard.Id == dashboardId && x.Operation.Device.OwnerId == userId)
            .Include(x => x.Operation)
                .ThenInclude(x => x.OperationValues)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        if (widgets.Count != 0)
            return widgets;

        return await context.Widgets
            .Where(x => x.Dashboard.Id == dashboardId)
            .Where(x => x.Operation.Device.DeviceSharings.Any(x => x.UserId == userId && x.SharingType >= DeviceSharingType.Get))
            .Include(x => x.Operation)
                .ThenInclude(x => x.OperationValues)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Widget?> GetWidget(Guid userId, Guid widgetId, CancellationToken cancellationToken)
    {
        var widget = await context.Widgets
            .Where(x => x.Id == widgetId)
            .Include(x => x.Operation)
                .ThenInclude(x => x.OperationValues)
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

        if (widget is null)
            return null;

        var isOwner = await context.Widgets
            .Where(x => x.Dashboard.Device.OwnerId == userId)
            .AnyAsync(cancellationToken);

        if (isOwner)
            return widget;

        var hasAccess = await context.DeviceSharings
            .Where(x => x.UserId == userId)
            .Where(x => x.SharingType >= DeviceSharingType.Get)
            .AnyAsync(cancellationToken);

        if (hasAccess)
            return widget;

        return null;
    }

    public Task<Widget?> GetWidget(Guid widgetId, CancellationToken cancellationToken) => context.Widgets
        .Where(x => x.Id == widgetId)
        .Include(x => x.Dashboard)
        .Include(x => x.Operation)
            .ThenInclude(x => x.OperationValues)
        .AsNoTracking()
        .FirstOrDefaultAsync(cancellationToken);

    //TODO: Transfer to command repository
    public Task<Widget?> GetWidgetTracked(Guid widgetId, CancellationToken cancellationToken) => context.Widgets
        .Where(x => x.Id == widgetId)
        .Include(x => x.Dashboard)
        .Include(x => x.Operation)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<bool> ExistsWidgetWithOperation(Guid userId, Guid operationId, CancellationToken cancellationToken) => context.Widgets
        .AnyAsync(w => w.Operation.Id == operationId && w.Operation.Device.OwnerId == userId, cancellationToken);

    public Task<List<Guid>> GetWidgetsByOperationId(Guid operationId, CancellationToken cancellationToken) => context.Widgets
        .Where(x => x.Operation.Id == operationId)
        .Select(x => x.Id)
        .ToListAsync(cancellationToken);

    public Task<Guid> GetDeviceIdByOperations(List<Guid> operationIds, CancellationToken cancellationToken) => context.Operations
        .Where(x => operationIds.Contains(x.Id))
        .AsNoTracking()
        .Select(x => x.Device.Id)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<List<Guid>> GetWidgetsByOperationIds(List<Guid> operationIds, CancellationToken cancellationToken) => context.Widgets
        .Where(x => operationIds.Contains(x.Operation.Id))
        .Select(x => x.Id)
        .ToListAsync(cancellationToken);
}