using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Models;

namespace Senswave.Devices.Domain.Devices.Services;

public interface IDeviceTileInterpreter
{
    Task<Result<DisplayDeviceModel>> Interpret(Guid deviceId, CancellationToken cancellationToken);
    Task<Result<DisplayDeviceModel>> Interpret(Device device);
}
