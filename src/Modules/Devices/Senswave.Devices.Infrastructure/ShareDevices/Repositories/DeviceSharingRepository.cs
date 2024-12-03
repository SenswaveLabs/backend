using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.ShareDevices.Entites;
using Senswave.Devices.Domain.ShareDevices.Repositories;

namespace Senswave.Devices.Infrastructure.ShareDevices.Repositories;

public class DeviceSharingRepository(DevicesContext context) : IDeviceSharingRepository
{
    public async Task<DeviceSharing?> GetDeviceSharing(Guid deviceSharing, CancellationToken cancellationToken)
        => await context.DeviceSharings
            .Include(x => x.Device)
            .Where(x => x.Id == deviceSharing)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<DeviceSharing?> GetDeviceSharing(Guid deviceId, Guid userId, DeviceSharingType lowestSharingType,
        CancellationToken cancellationToken)
        => await context.DeviceSharings
            .Include(x => x.Device)
            .ThenInclude(x => x.Tile)
            .Where(x => x.UserId == userId && x.Device.Id == deviceId && x.SharingType >= lowestSharingType)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task DeleteDeviceSharing(DeviceSharing deviceSharing, CancellationToken cancellationToken)
    {
        context.DeviceSharings.Remove(deviceSharing);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IList<DeviceSharing>> GetAllDeviceSharings(Guid deviceId, CancellationToken cancellationToken)
        => await context.DeviceSharings
            .Include(x => x.Device)
            .Where(x => x.Device.Id == deviceId)
            .ToListAsync(cancellationToken);

    public async Task SaveSharings(List<DeviceSharing> deviceSharings, CancellationToken cancellationToken)
    {
        foreach (var ds in deviceSharings)
        {
            context.DeviceSharings.Add(ds);
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> CheckPrivilegeForFewDevices(IList<Guid> deviceIds, Guid userId, DeviceSharingType sharingType)
    {
        var privileges = (await context.DeviceSharings
            .Include(x => x.Device)
            .Where(x => x.UserId == userId)
            .Where(x => deviceIds.Contains(x.Device.Id))
            .Where(x => x.SharingType >= sharingType)
            .ToListAsync())
            .Select(x=> x.Device.Id)
            .ToHashSet();

        foreach (var deviceId in deviceIds)
        {
            if (!privileges.Contains(deviceId))
                return false;
        }

        return true;
    }
}