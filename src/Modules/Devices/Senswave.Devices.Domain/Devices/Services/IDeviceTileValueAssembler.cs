using Senswave.Abstractions.Resulting;

namespace Senswave.Devices.Domain.Devices.Services;

public interface IDeviceTileValueAssembler
{
    Task<Result<string>> Assemble(Guid deviceId, string value, CancellationToken cancellationToken);
}
