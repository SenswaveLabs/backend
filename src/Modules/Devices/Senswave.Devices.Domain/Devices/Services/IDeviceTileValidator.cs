using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Shared.Resulting;

namespace Senswave.Devices.Domain.Devices.Services;

//todo: currently obsolete 
public interface IDeviceTileValidator
{
    Task<Result<string>> Validate(DeviceTileType operationType, string configuration);
}
