using Senswave.Devices.Domain.Dashboards.Entities;

namespace Senswave.Devices.Domain.Dashboards.Repositories;

public interface IWidgetQueryRepository
{
    Task<Widget?> GetWidget(Guid userId, Guid widgetId, CancellationToken cancellationToken);
    Task<Widget?> GetWidgetTracked(Guid userId, Guid widgetId, CancellationToken cancellationToken);

    Task<bool> ExistsWidgetWithOperation(Guid userId, Guid operationId, CancellationToken cancellationToken);
}