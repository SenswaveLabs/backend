using Senswave.Devices.Domain.Widgets.Entities;

namespace Senswave.Devices.Domain.Widgets.Repositories;

public interface IWidgetCommandRepository
{
    Task<Widget?> GetWidget(Guid widgetId, CancellationToken cancellationToken);
    Task<Widget?> GetWidget(Guid userId, Guid widgetId, CancellationToken cancellationToken);
    Task SaveWidget(Widget widget, CancellationToken cancellationToken);

    Task UploadWidget(Widget widget, CancellationToken cancellationToken);

    Task DeleteWidget(Widget widget, CancellationToken cancellationToken);
}