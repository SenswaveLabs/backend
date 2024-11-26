using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.ShareDevices.Entites;

namespace Senswave.Devices.Infrastructure.Devices.Repositories;

public class DevicesCommandRepository(DevicesContext context) : IDeviceCommandRepository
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

    public async Task<Device?> GetDevice(Guid userId, Guid deviceId, CancellationToken cancellationToken)
    {
        var device = await context.Devices
            .Where(x => x.Id == deviceId && x.OwnerId == userId)
            .Include(x => x.Tile)
                .ThenInclude(x => x.Operation)
                .ThenInclude(x => x.OperationValues)
            .FirstOrDefaultAsync(cancellationToken);

        if (device is not null)
            return device;
        
        var sharing = await context.DeviceSharings
            .Where(x => x.UserId == userId && x.Device.Id == deviceId && x.SharingType >= DeviceSharingType.Invoke)
            .Include(x => x.Device)
                .ThenInclude(x => x.Tile)
                .ThenInclude(x => x.Operation)
                .ThenInclude(x => x.OperationValues)
            .FirstOrDefaultAsync(cancellationToken);

        return sharing?.Device;
    }
}