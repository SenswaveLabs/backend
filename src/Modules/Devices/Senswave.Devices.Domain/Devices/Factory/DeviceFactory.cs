using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Types;
using Senswave.Devices.Domain.Operations.Factory;

namespace Senswave.Devices.Domain.Devices.Factory;

public class DeviceFactory(
    IDeviceQueryRepository queryRepository,
    OperationFactory operationFactory,
    ILogger<DeviceFactory> logger)
{
    public IDevice Create(Device device)
    {
        throw new NotImplementedException();
    }
}
