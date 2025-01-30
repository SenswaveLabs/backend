using Senswave.Abstractions.Resulting;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Widgets.Services;

public interface IWidgetActionService
{
    Task<Result> Action(Guid widgetId, JsonNode value, CancellationToken cancellationToken);
    Task WidgetActionEvent(List<Guid> operationIds, CancellationToken cancellationToken);
}
