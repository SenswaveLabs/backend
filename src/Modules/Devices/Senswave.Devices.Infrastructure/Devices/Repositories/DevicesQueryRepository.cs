using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.ShareDevices.Enums;

namespace Senswave.Devices.Infrastructure.Devices.Repositories;

internal class DevicesQueryRepository(DevicesContext context) : IDeviceQueryRepository
{

    public Task<Device?> GetDeviceByName(Guid userId, Guid homeId, string name, CancellationToken cancellationToken) => context.Devices
        .FirstOrDefaultAsync(x => x.OwnerId == userId && x.HomeReferenceId == homeId && x.Name == name, cancellationToken);

    public Task<int> CountDevicesForHome(Guid homeId, CancellationToken cancellationToken) => context.Devices
        .CountAsync(x => x.HomeReferenceId == homeId, cancellationToken);

    public async Task<Device?> GetDevice(Guid userId, Guid deviceId, CancellationToken cancellationToken) => await context.Devices
        .Where(x => x.OwnerId == userId)
        .Where(x => x.Id == deviceId)
        .FirstOrDefaultAsync(cancellationToken);

    public async Task<Device?> GetWholeDevice(Guid userId, Guid deviceId, CancellationToken cancellationToken)
        => await context.Devices
        .Where(x => x.OwnerId == userId && x.Id == deviceId)
        .Include(x => x.Tile)
        .ThenInclude(x => x!.Operation)
        .Include(x => x.Operations)
        .Include(x => x.Dashboards)
        .FirstOrDefaultAsync(cancellationToken);

    public async Task<IList<Device>> GetAllDevicesForIds(List<Guid> ids, Guid userId,CancellationToken cancellationToken) => await context.Devices
            .Where(x => x.OwnerId == userId)
            .Where(x => ids.Contains(x.Id))
            .ToListAsync(cancellationToken);

    public Task<Device?> GetDeviceWithTile(Guid deviceId, CancellationToken cancellationToken) => context.Devices
            .Where(x => x.Id == deviceId)
            .Include(x => x.Tile)
                .ThenInclude(x => x.Operation)
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

    public Task<List<Device>> GetDevicesWithTiles(Guid homeId, int page, int size, CancellationToken cancellationToken) => context.Devices
                .Where(x => x.HomeReferenceId == homeId)
                .OrderBy(x => x.Name)
                .Skip((page - 1) * size)
                .Take(size)
                .Include(x => x.Tile)
                    .ThenInclude(x => x.Operation)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

    public Task<List<Device>> GetDevicesWithTiles(Guid homeId, CancellationToken cancellationToken) => context.Devices
            .Where(x => x.HomeReferenceId == homeId)
            .OrderBy(x => x.Name)
            .Include(x => x.Tile)
                .ThenInclude(x => x.Operation)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public Task<List<Guid>> GetDevicesByHome(Guid homeId, CancellationToken cancellationToken) => context.Devices
        .Where(x => x.HomeReferenceId == homeId)
        .AsNoTracking()
        .Select(x => x.Id)
        .ToListAsync(cancellationToken);

    public Task<Device?> GetDeviceByOperationsIfTileOperationAction(List<Guid> operationIds, CancellationToken cancellationToken)
    {
        return context.Devices
            .Where(x => x.Tile != null)
            .Where(x => x.Tile!.Operation != null)
            .Where(x => operationIds.Any(y => y == x.Tile!.Operation!.Id))
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<Guid> GetHomeIdByDevice(Guid deviceId, CancellationToken cancellationToken) => context.Devices
        .Where(x => x.Id == deviceId)
        .AsNoTracking()
        .Select(x => x.HomeReferenceId)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<bool> IsDeviceOwner(Guid userId, Guid deviceId, CancellationToken cancellationToken) => context.Devices
        .Where(x => x.OwnerId == userId)
        .Where(x => x.Id == deviceId)
        .AsNoTracking()
        .AnyAsync(cancellationToken);

    public Task<bool> IsDeviceShared(Guid userId, Guid deviceId, CancellationToken cancellationToken) => context.DeviceSharings
        .Where(x => x.UserId == userId)
        .Where(x => x.Device.Id == deviceId)
        .AsNoTracking()
        .AnyAsync(cancellationToken);

    public Task<bool> HasDisplayAccessToDevice(Guid userId, Guid deviceId, CancellationToken cancellationToken) => context.DeviceSharings
        .Where(x => x.UserId == userId)
        .Where(x => x.Device.Id == deviceId)
        .Where(x => x.SharingType >= DeviceSharingType.Display)
        .AsNoTracking()
        .AnyAsync(cancellationToken);

    public Task<bool> HasActionAccessToDevice(Guid userId, Guid deviceId, CancellationToken cancellationToken) => context.DeviceSharings
        .Where(x => x.UserId == userId)
        .Where(x => x.Device.Id == deviceId)
        .Where(x => x.SharingType >= DeviceSharingType.Action)
        .AsNoTracking()
        .AnyAsync(cancellationToken);

    public Task<bool> HasManageAccessToDevice(Guid userId, Guid deviceId, CancellationToken cancellationToken) => context.DeviceSharings
        .Where(x => x.UserId == userId)
        .Where(x => x.Device.Id == deviceId)
        .Where(x => x.SharingType >= DeviceSharingType.Manage)
        .AsNoTracking()
        .AnyAsync(cancellationToken);

    public Task<bool> DeviceNameUsedInHome(Guid homeId, string name, CancellationToken cancellationToken) => context.Devices
        .Where(x => x.HomeReferenceId == homeId)
        .Where(x => x.Name == name)
        .AsNoTracking()
        .AnyAsync(cancellationToken);
}
