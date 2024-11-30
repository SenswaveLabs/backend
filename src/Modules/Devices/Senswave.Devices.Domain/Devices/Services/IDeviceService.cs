using Senswave.Abstractions.Resulting;

namespace Senswave.Devices.Domain.Devices.Services;

public interface IDeviceService
{
    Task<Result> TileAction(Guid deviceId, Guid operationId, string value, CancellationToken cancellationToken);
    Task OperationAction(List<Guid> operationIds, CancellationToken cancellationToken);
}
