using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;

namespace Senswave.Devices.Infrastructure.Dashboards.Repositories;

internal class WidgetQueryRepository(DevicesContext context): IWidgetQueryRepository
{
    public Task<Widget?> GetWidget(Guid userId, Guid widgetId, CancellationToken cancellationToken)
    {
        return context.Widgets
            .Where(x => x.Id == widgetId && x.Dashboard.OwnerId == userId)
            .Include(x => x.Dashboard)
            .Include(x => x.Operation)
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<Widget?> GetWidgetTracked(Guid userId, Guid widgetId, CancellationToken cancellationToken)
        => context.Widgets
            .Where(x => x.Id == widgetId && x.Dashboard.OwnerId == userId)
            .Include(x => x.Dashboard)
            .Include(x => x.Operation)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<bool> ExistsWidgetWithOperation(Guid userId, Guid operationId, CancellationToken cancellationToken)
        => context.Widgets
            .AnyAsync(w => w.Operation.Id == operationId && w.Operation.Device.OwnerId == userId, cancellationToken);
}