using Senswave.Devices.Domain.Widgets.Entities;

namespace Senswave.Devices.Domain.Widgets.Repositories;

public interface IWidgetQueryRepository
{
    Task<List<Widget>> GetWidgets(Guid dashboardId, CancellationToken cancellationToken);
    Task<Widget?> GetWidget(Guid widgetId, CancellationToken cancellationToken);
    Task<List<Guid>> GetWidgetsByOperationId(Guid operationId, CancellationToken cancellationToken);
    Task<Guid> GetDeviceIdByOperations(List<Guid> operationIds, CancellationToken cancellationToken);
    Task<List<Guid>> GetWidgetsByOperationIds(List<Guid> operationIds, CancellationToken cancellationToken);
    Task<Guid> GetDeviceIdByWidgetId(Guid widgetId, CancellationToken cancellationToken);
}