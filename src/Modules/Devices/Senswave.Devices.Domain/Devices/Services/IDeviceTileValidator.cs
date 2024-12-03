using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Devices.Enums;

namespace Senswave.Devices.Domain.Devices.Services;

public interface IDeviceTileValidator
{
    Task<Result<string>> Validate(DeviceTileType operationType, string configuration);
}
