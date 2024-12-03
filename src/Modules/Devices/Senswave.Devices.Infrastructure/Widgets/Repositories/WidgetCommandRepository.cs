using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.ShareDevices.Entites;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Repositories;

namespace Senswave.Devices.Infrastructure.Widgets.Repositories;

public class WidgetCommandRepository(DevicesContext context) : IWidgetCommandRepository
{
    public Task<Widget?> GetWidget(Guid widgetId, CancellationToken cancellationToken) => context.Widgets
        .Where(x => x.Id == widgetId)
        .Include(x => x.Dashboard)
        .Include(x => x.Operation)
        .FirstOrDefaultAsync(cancellationToken);

    public async Task<Widget?> GetWidget(Guid userId, Guid widgetId, CancellationToken cancellationToken)
    {
        var widget = await context.Widgets
            .Where(x => x.Id == widgetId)
            .Where(x => x.Dashboard.Device.OwnerId == userId)
            .Include(x => x.Dashboard)
            .Include(x => x.Operation)
            .FirstOrDefaultAsync(cancellationToken);

        widget ??= await context.Widgets
            .Where(x => x.Id == widgetId)
            .Where(x => x.Dashboard.Device.DeviceSharings.Any(x => x.UserId == userId && x.SharingType >= DeviceSharingType.Invoke))
            .Include(x => x.Dashboard)
            .Include(x => x.Operation)
            .FirstOrDefaultAsync(cancellationToken);

        return widget;
    }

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