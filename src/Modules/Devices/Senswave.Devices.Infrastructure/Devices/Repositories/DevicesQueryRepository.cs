using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.ShareDevices.Entites;

namespace Senswave.Devices.Infrastructure.Devices.Repositories;

internal class DevicesQueryRepository(DevicesContext context) : IDevicesQueryRepository
{
    public Task<List<Device>> GetDevicesWithOperations(Guid homeId, int page, int size, CancellationToken cancellation)
#pragma warning disable CS8602 // Wyłuskanie odwołania, które może mieć wartość null.
        => context.Devices
        .Where(x => x.HomeReferenceId == homeId)
        .Include(x => x.Tile)
        .ThenInclude(x => x!.Operation)
        .ThenInclude(x => x.OperationValues)
        .OrderBy(x => x.Name)
        .Skip((page - 1) * size)
        .Take(size)
        .AsNoTracking()
        .ToListAsync(cancellation);
#pragma warning restore CS8602 // Wyłuskanie odwołania, które może mieć wartość null.

    public Task<Device?> GetDeviceWithOperation(Guid userId, Guid deviceId, CancellationToken cancellationToken)
        => context.Devices
            .Where(d => d.OwnerId == userId && d.Id == deviceId)
            .Include(d => d.Tile)
            .ThenInclude(t => t.Operation)
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);


    public Task<Device?> GetDeviceByName(Guid userId, Guid homeId, string name, CancellationToken cancellationToken)
        => context.Devices
        .FirstOrDefaultAsync(x => x.OwnerId == userId && x.HomeReferenceId == homeId && x.Name == name, cancellationToken);

    public Task<int> CountDevicesForHome(Guid homeId, CancellationToken cancellationToken)
        => context.Devices
        .CountAsync(x => x.HomeReferenceId == homeId, cancellationToken);

    public async Task<Device?> GetDevice(Guid userId, Guid deviceId, CancellationToken cancellationToken)
        => await context.Devices
        .FirstOrDefaultAsync(x => x.OwnerId == userId && x.Id == deviceId, cancellationToken);

    public async Task<Device?> GetDevice(Guid deviceId, CancellationToken cancellationToken)
        => await context.Devices
            .FirstOrDefaultAsync(x => x.Id == deviceId, cancellationToken);

    public async Task<Device?> GetWholeDevice(Guid userId, Guid deviceId, CancellationToken cancellationToken)
        => await context.Devices
        .Where(x => x.OwnerId == userId && x.Id == deviceId)
        .Include(x => x.Tile)
        .ThenInclude(x => x!.Operation)
        .Include(x => x.Operations)
        .Include(x => x.Dashboards)
        .FirstOrDefaultAsync(cancellationToken);

    public async Task<Device?> GetDeviceWithOperationsAndTile(Guid userId, Guid deviceId, CancellationToken cancellationToken)
        => await context.Devices
        .Include(x => x.Tile)
        .Include(x => x.Operations)
        .FirstOrDefaultAsync(x => x.OwnerId == userId && x.Id == deviceId, cancellationToken);

    public async Task<IList<Device>> GetAllDevicesForIds(List<Guid> ids, Guid userId,
        CancellationToken cancellationToken)
        => await context.Devices
            .Where(x => x.OwnerId == userId)
            .Where(x => ids.Contains(x.Id))
            .ToListAsync(cancellationToken);

    public Task<Device?> GetDeviceWithTile(Guid deviceId, CancellationToken cancellationToken) => context.Devices
            .Where(x => x.Id == deviceId)
            .Include(x => x.Tile)
                .ThenInclude(x => x.Operation)
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<Device?> GetDeviceWithTile(Guid userId, Guid deviceId, CancellationToken cancellationToken)
    {
        var device = await context.Devices
            .Where(x => x.Id == deviceId && x.OwnerId == userId)
            .Include(x => x.Tile)
                .ThenInclude(x => x.Operation)
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

        if (device is not null)
            return device;

        var sharing = await context.DeviceSharings
            .Where(x => x.UserId == userId && x.Device.Id == deviceId && x.SharingType >= DeviceSharingType.Get)
            .Include(x => x.Device)
                .ThenInclude(x => x.Tile)
                .ThenInclude(x => x.Operation)
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

        return sharing?.Device;
    }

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
}
