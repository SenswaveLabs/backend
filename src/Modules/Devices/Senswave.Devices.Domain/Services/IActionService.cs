namespace Senswave.Devices.Domain.Services;

public interface IActionService
{
    Task<Result> SendEventsByOperationIds(List<Guid> operationIds, CancellationToken cancellationToken);

    Task<Result> TileAction(Guid deviceId, Guid operationId, JsonValue value, CancellationToken cancellationToken);

    Task<Result> WidgetAction(Guid widgetId, JsonValue value, CancellationToken cancellationToken);

    Task<Result> ExternalAction(Guid operationId, JsonValue value, CancellationToken cancellationToken);
}
