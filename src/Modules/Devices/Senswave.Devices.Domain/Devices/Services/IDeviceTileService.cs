using Senswave.Abstractions.Resulting;

namespace Senswave.Devices.Domain.Devices.Services;

public interface IDeviceTileService
{
    Task<Result> Action(Guid deviceId, Guid operationId, string value, CancellationToken cancellationToken);
}
