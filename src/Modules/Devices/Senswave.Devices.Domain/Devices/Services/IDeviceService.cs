using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Models;

namespace Senswave.Devices.Domain.Devices.Services;

public interface IDeviceService
{
    Task<Result<DisplayDeviceModel>> Interpret(Guid deviceId, CancellationToken cancellationToken);
    Task<DisplayDeviceModel> Interpret(Device device);
    Task<Result<JsonValue>> Assemble(Guid deviceId, JsonValue value, CancellationToken cancellationToken);
}
