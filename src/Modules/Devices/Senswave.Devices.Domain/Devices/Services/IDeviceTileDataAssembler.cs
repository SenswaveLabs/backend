using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Shared.Resulting;

namespace Senswave.Devices.Domain.Devices.Services;

//todo: currently obsolete 
public interface IDeviceTileDataAssembler
{
    Result<string> Assemble(Device device);
}
