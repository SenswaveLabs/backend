using Senswave.Devices.Domain.Dashboards.Entities;

namespace Senswave.Devices.Domain.Dashboards.Repositories;

public interface IWidgetCommandRepository
{
    Task SaveWidget(Widget widget, CancellationToken cancellationToken);

    Task UploadWidget(Widget widget, CancellationToken cancellationToken);

    Task DeleteWidget(Widget widget, CancellationToken cancellationToken);
}