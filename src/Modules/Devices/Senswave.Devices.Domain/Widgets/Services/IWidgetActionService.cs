using Senswave.Abstractions.Resulting;

namespace Senswave.Devices.Domain.Widgets.Services;

public interface IWidgetActionService
{
    Task<Result> Action(Guid deviceId, Guid widgetId, Guid operationId, string value, CancellationToken cancellationToken);
    Task WidgetActionEvent(List<Guid> operationIds, CancellationToken cancellationToken);
}
