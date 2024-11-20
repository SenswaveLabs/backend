using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Devices.Entities;

namespace Senswave.Devices.Domain.Devices.Services;

//todo: currently obsolete 
public interface IDeviceTileAssembler
{
    Result<string> Assemble(Device device);
}
