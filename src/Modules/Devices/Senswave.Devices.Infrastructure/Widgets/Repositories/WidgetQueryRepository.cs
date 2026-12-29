using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Infrastructure.Operations.Extensions;

namespace Senswave.Devices.Infrastructure.Widgets.Repositories;

internal sealed class WidgetQueryRepository(DevicesContext context) : IWidgetQueryRepository
{
    public async Task<Widget?> GetWidgetWithOperation(Guid widgetId, CancellationToken cancellationToken)
    {
        var widgets = await GetWidgetsWithOperation([widgetId], cancellationToken);

        return widgets.FirstOrDefault();
    }

    public Task<List<Guid>> GetWidgetsByOperationId(Guid operationId, CancellationToken cancellationToken) => context.Widgets
        .Where(x => x.Operation!.Id == operationId)
        .AsNoTracking()
        .Select(x => x.Id)
        .ToListAsync(cancellationToken);

    public Task<Guid> GetDeviceIdByOperations(List<Guid> operationIds, CancellationToken cancellationToken) => context.Operations
        .Where(x => operationIds.Contains(x.Id))
        .AsNoTracking()
        .Select(x => x.Device!.Id)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<List<Guid>> GetWidgetsByOperationIds(List<Guid> operationIds, CancellationToken cancellationToken) => context.Widgets
        .Where(x => operationIds.Contains(x.Operation!.Id))
        .AsNoTracking()
        .Select(x => x.Id)
        .ToListAsync(cancellationToken);

    public Task<Guid> GetDeviceIdByWidgetId(Guid widgetId, CancellationToken cancellationToken) => context.Widgets
        .Where(x => x.Id == widgetId)
        .AsNoTracking()
        .Select(x => x.Operation!.Device!.Id)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<List<Operation>> GetOperationWithWidgets(Guid deviceId, CancellationToken cancellationToken) => context.Operations
        .Include(x => x.Widgets)
        .Where(x => x.DeviceId == deviceId)
        .AsNoTracking()
        .ToListAsync(cancellationToken);

    public async Task<List<Widget>> GetWidgetsWithOperation(List<Guid> widgetIds, CancellationToken cancellationToken)
    {
        var widgets = await context.Widgets
            .Where(x => widgetIds.Contains(x.Id))
            .Include(x => x.Operation)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var lastValues = await context.Operations
            .Where(operation => operation.Widgets.Any(widget => widgetIds.Contains(widget.Id)))
            .SelectLastValues()
            .ToListAsync(cancellationToken);

        widgets.Select(widget => widget.Operation)
            .OfType<Operation>()
            .AssignLoadedValues(lastValues);

        return widgets;
    }
}
