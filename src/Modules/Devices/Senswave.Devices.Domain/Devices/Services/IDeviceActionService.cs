namespace Senswave.Devices.Domain.Devices.Services;

public interface IDeviceActionService
{
    Task<Result> TileAction(Guid deviceId, Guid operationId, JsonValue value, CancellationToken cancellationToken);

    Task DeviceTileActionEvent(List<Guid> operationIds, CancellationToken cancellationToken);
}
