using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Models;

namespace Senswave.Devices.Domain.Widgets.Repositories;

public interface IWidgetCommandRepository
{
    Task<int> CountWidgetsByOperation(Guid operationId, CancellationToken cancellationToken);

    Task<Widget?> GetWidget(Guid widgetId, CancellationToken cancellationToken);

    Task<Result> CreateWidget(Widget widget, CancellationToken cancellationToken);

    Task<Result> UpdateWidget(Widget widget, CancellationToken cancellationToken);

    Task<Result> DeleteWidget(Guid widgetId, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes the widget and removes its position from every dashboard of the device, in one transaction.
    /// </summary>
    Task<Result<DeletedWidgetModel>> DeleteWidgetWithPositions(Guid widgetId, CancellationToken cancellationToken);

    Task<Operation?> GetOperationWithDevice(Guid operationId, CancellationToken cancellationToken);

    Task<bool> WidgetNameUsed(Guid operationId, string name, CancellationToken cancellationToken);
}
