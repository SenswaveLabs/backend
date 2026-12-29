using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Infrastructure.Devices.Extensions;

internal static class DeviceExtensions
{
    public static IEnumerable<Operation> GetLoadedOperations(this Device device)
    {
        Operation?[] operations =
        [
            .. device.Operations,
            device.Tile?.SwitchOperation,
            device.Tile?.DisplayableOperation,
            device.Presence?.Operation
        ];

        return operations.OfType<Operation>();
    }
}
