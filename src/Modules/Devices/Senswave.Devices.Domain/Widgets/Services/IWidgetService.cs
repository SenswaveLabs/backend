using Senswave.Abstractions.Resulting;

namespace Senswave.Devices.Domain.Widgets.Services;

public interface IWidgetService
{
    Task<Result> Action(Guid deviceId, Guid widgetId, Guid operationId, string value, CancellationToken cancellationToken);
    Task OperationAction(List<Guid> operationIds, CancellationToken cancellationToken);
}
