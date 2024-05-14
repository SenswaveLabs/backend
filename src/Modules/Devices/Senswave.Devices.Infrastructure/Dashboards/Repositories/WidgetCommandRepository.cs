using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;

namespace Senswave.Devices.Infrastructure.Dashboards.Repositories;

public class WidgetCommandRepository(DevicesContext context): IWidgetCommandRepository
{
    public async Task SaveWidget(Widget widget, CancellationToken cancellationToken)
    {
        await context.Widgets.AddAsync(widget, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}