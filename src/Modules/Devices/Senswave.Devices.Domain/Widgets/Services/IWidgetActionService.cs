using Senswave.Abstractions.Resulting;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Widgets.Services;

public interface IWidgetActionService
{
    Task<Result<Guid>> WidgetAction(Guid widgetId, JsonValue value, CancellationToken cancellationToken);

    Task WidgetActionEvent(List<Guid> operationIds, CancellationToken cancellationToken);
}
