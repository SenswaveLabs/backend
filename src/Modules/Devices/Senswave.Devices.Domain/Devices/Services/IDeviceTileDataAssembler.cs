using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Devices.Entities;

namespace Senswave.Devices.Domain.Devices.Services;

//todo: currently obsolete 
public interface IDeviceTileDataAssembler
{
    Result<string> Assemble(Device device);
}
