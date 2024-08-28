using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;

namespace Senswave.Devices.Infrastructure.Dashboards.Repositories;

public class WidgetCommandRepository(DevicesContext context): IWidgetCommandRepository
{
    public async Task SaveWidget(Widget widget, CancellationToken cancellationToken)
    {
        if (widget.Dashboard != null)
        {
            context.Dashboards.Attach(widget.Dashboard);
        }

        if (widget.Operation != null)
        {
            context.Operations.Attach(widget.Operation);
        }

        await context.Widgets.AddAsync(widget, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UploadWidget(Widget widget, CancellationToken cancellationToken)
    {
        context.Widgets.Update(widget);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteWidget(Widget widget, CancellationToken cancellationToken)
    {
        context.Widgets.Remove(widget);
        await context.SaveChangesAsync(cancellationToken);
    }

    
}