using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Repositories;

namespace Senswave.Devices.Infrastructure.Widgets.Repositories;

internal class WidgetQueryRepository(DevicesContext context) : IWidgetQueryRepository
{
    public Task<Widget?> GetWidget(Guid widgetId, CancellationToken cancellationToken) => context.Widgets
        .Where(x => x.Id == widgetId)
        .Include(x => x.Dashboard)
        .Include(x => x.Operation)
            .ThenInclude(x => x.OperationValues)
        .AsNoTracking()
        .FirstOrDefaultAsync(cancellationToken);

    public Task<Widget?> GetWidgetTracked(Guid widgetId, CancellationToken cancellationToken) => context.Widgets
        .Where(x => x.Id == widgetId)
        .Include(x => x.Dashboard)
        .Include(x => x.Operation)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<bool> ExistsWidgetWithOperation(Guid userId, Guid operationId, CancellationToken cancellationToken) => context.Widgets
        .AnyAsync(w => w.Operation.Id == operationId && w.Operation.Device.OwnerId == userId, cancellationToken);
}