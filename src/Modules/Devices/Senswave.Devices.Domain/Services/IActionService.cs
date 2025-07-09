using Senswave.Abstractions.Resulting;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Services;

public interface IActionService
{
    Task<Result> SendEventsByOperationIds(List<Guid> operationIds, CancellationToken cancellationToken);

    Task<Result> TileAction(Guid deviceId, Guid operationId, JsonValue value, CancellationToken cancellationToken);

    Task<Result> WidgetAction(Guid widgetId, JsonValue value, CancellationToken cancellationToken);
}
