using Senswave.Devices.Domain.Widgets.Entities;

namespace Senswave.Devices.Domain.Widgets.Repositories;

public interface IWidgetQueryRepository
{
    Task<List<Widget>> GetWidgets(Guid dashboardId, Guid userId, CancellationToken cancellationToken);

    Task<Widget?> GetWidget(Guid userId, Guid widgetId, CancellationToken cancellationToken);
    Task<Widget?> GetWidget(Guid widgetId, CancellationToken cancellationToken);

    Task<Widget?> GetWidgetTracked(Guid widgetId, CancellationToken cancellationToken);

    Task<bool> ExistsWidgetWithOperation(Guid userId, Guid operationId, CancellationToken cancellationToken);

    Task<List<Guid>> GetWidgetsByOperationId(Guid operationId, CancellationToken cancellationToken);
    Task<Guid> GetDeviceIdByOperations(List<Guid> operationIds, CancellationToken cancellationToken);
    Task<List<Guid>> GetWidgetsByOperationIds(List<Guid> operationIds, CancellationToken cancellationToken);
}