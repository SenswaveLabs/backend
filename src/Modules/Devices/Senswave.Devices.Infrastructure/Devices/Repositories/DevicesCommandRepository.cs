using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Repositories;

namespace Senswave.Devices.Infrastructure.Devices.Repositories;

public class DevicesCommandRepository(DevicesContext context): IDeviceCommandRepository
{
    public async Task<Device> SaveDevice(Device device, CancellationToken cancellationToken)
    {
        var addedDevice = context.Devices.Add(device);
        await context.SaveChangesAsync(cancellationToken);

        return addedDevice.Entity;
    }

    public async Task UpdateDevice(Device device, CancellationToken cancellationToken)
    {
        context.Update(device);
        context.Update(device.Tile);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteDevice(Device device, CancellationToken cancellationToken)
    {
        context.Devices.Remove(device);
        await context.SaveChangesAsync(cancellationToken);
    }
}