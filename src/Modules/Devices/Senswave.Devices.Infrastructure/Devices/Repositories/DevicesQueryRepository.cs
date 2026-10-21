using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.TileTypes.Display;
using System.Text.Json;
using Senswave.Devices.Domain.ShareDevices.Enums;

namespace Senswave.Devices.Infrastructure.Devices.Repositories;

internal class DevicesQueryRepository(DevicesContext context) : IDeviceQueryRepository
{
    public Task<Device?> GetDeviceByName(Guid homeId, string name, CancellationToken cancellationToken) => context.Devices
        .Where(x => x.HomeReference.HomeId == homeId)
        .Where(x => x.Name == name)
        .AsNoTracking()
        .FirstOrDefaultAsync(cancellationToken);

    public Task<int> CountDevicesForHome(Guid homeId, CancellationToken cancellationToken) => context.Devices
        .Where(x => x.HomeReference.HomeId == homeId)
        .AsNoTracking()
        .CountAsync(cancellationToken);

    public async Task<Device?> GetDevice(Guid deviceId, CancellationToken cancellationToken)
    {
        var device = await context.Devices
            .Where(x => x.Id == deviceId)
            .Include(x => x.Tile)
                .ThenInclude(x => x.SwitchOperation)
            .Include(x => x.Tile)
                .ThenInclude(x => x.DisplayableOperation)
            .Include(x => x.Presence)
                .ThenInclude(x => x!.Operation)
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

        if (device is not null) await LoadDisplayReadings([device], cancellationToken);
        return device;
    }

    public async Task<List<Device>> GetDevices(Guid homeId, int page, int size, CancellationToken cancellationToken)
    {
        var devices = await context.Devices
            .Where(x => x.HomeReference.HomeId == homeId)
            .OrderBy(x => x.Name)
            .Skip((page - 1) * size)
            .Take(size)
            .Include(x => x.Tile)
                .ThenInclude(x => x.SwitchOperation)
            .Include(x => x.Tile)
                .ThenInclude(x => x.DisplayableOperation)
            .Include(x => x.Presence)
                .ThenInclude(x => x!.Operation)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        await LoadDisplayReadings(devices, cancellationToken);
        return devices;
    }

    public async Task<List<Device>> GetDevices(Guid homeId, CancellationToken cancellationToken)
    {
        var devices = await context.Devices
            .Where(x => x.HomeReference.HomeId == homeId)
            .OrderBy(x => x.Name)
            .Include(x => x.Tile)
                .ThenInclude(x => x.SwitchOperation)
            .Include(x => x.Tile)
                .ThenInclude(x => x.DisplayableOperation)
            .Include(x => x.Presence)
                .ThenInclude(x => x!.Operation)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        await LoadDisplayReadings(devices, cancellationToken);
        return devices;
    }

    public Task<List<Guid>> GetDevicesByHome(Guid homeId, CancellationToken cancellationToken) => context.Devices
        .Where(x => x.HomeReference.HomeId == homeId)
        .AsNoTracking()
        .Select(x => x.Id)
        .ToListAsync(cancellationToken);

    public async Task<Device?> GetDeviceByOperationsIfTileOperationAction(List<Guid> operationIds, CancellationToken cancellationToken)
    {
        var devices = await context.Devices
            .Where(device => device.Operations.Any(operation => operationIds.Contains(operation.Id)))
            .Include(device => device.Tile)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return devices.FirstOrDefault(device =>
            device.Tile.SwitchOperationId is Guid actionId && operationIds.Contains(actionId) ||
            device.Tile.Type == DeviceTileType.Display &&
            (device.Tile.DisplayableOperationId is Guid primaryId && operationIds.Contains(primaryId) ||
             JsonSerializer.Deserialize<DisplayDeviceTileConfiguration>(device.Tile.Configuration, JsonSerializerOptions.Web)!
                 .Readings.Any(reading => operationIds.Contains(reading.OperationId))));
    }

    public Task<Guid> GetHomeIdByDevice(Guid deviceId, CancellationToken cancellationToken) => context.Devices
        .Where(x => x.Id == deviceId)
        .AsNoTracking()
        .Select(x => x.HomeReference.HomeId)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<bool> IsDeviceOwner(Guid userId, Guid deviceId, CancellationToken cancellationToken) => context.Devices
        .Where(x => x.HomeReference.OwnerId == userId)
        .Where(x => x.Id == deviceId)
        .AsNoTracking()
        .AnyAsync(cancellationToken);

    public Task<bool> IsDeviceShared(Guid userId, Guid deviceId, CancellationToken cancellationToken) => context.DeviceSharings
        .Where(x => x.UserId == userId)
        .Where(x => x.Device!.Id == deviceId)
        .AsNoTracking()
        .AnyAsync(cancellationToken);

    public Task<bool> HasDisplayAccessToDevice(Guid userId, Guid deviceId, CancellationToken cancellationToken) => context.DeviceSharings
        .Where(x => x.UserId == userId)
        .Where(x => x.Device!.Id == deviceId)
        .Where(x => x.SharingType >= DeviceSharingType.Display)
        .AsNoTracking()
        .AnyAsync(cancellationToken);

    public Task<bool> HasActionAccessToDevice(Guid userId, Guid deviceId, CancellationToken cancellationToken) => context.DeviceSharings
        .Where(x => x.UserId == userId)
        .Where(x => x.Device!.Id == deviceId)
        .Where(x => x.SharingType >= DeviceSharingType.Action)
        .AsNoTracking()
        .AnyAsync(cancellationToken);

    public Task<bool> HasManageAccessToDevice(Guid userId, Guid deviceId, CancellationToken cancellationToken) => context.DeviceSharings
        .Where(x => x.UserId == userId)
        .Where(x => x.Device!.Id == deviceId)
        .Where(x => x.SharingType >= DeviceSharingType.Manage)
        .AsNoTracking()
        .AnyAsync(cancellationToken);

    public Task<bool> DeviceNameUsedInHome(Guid homeId, string name, CancellationToken cancellationToken) => context.Devices
        .Where(x => x.HomeReference.HomeId == homeId)
        .Where(x => x.Name == name)
        .AsNoTracking()
        .AnyAsync(cancellationToken);

    public Task<Guid> GetDeviceIdByWidgetId(Guid widgetId, CancellationToken cancellationToken) => context.Widgets
        .Where(x => x.Id == widgetId)
        .Select(x => x.Operation!)
        .Select(x => x.Device!.Id)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<Guid> GetDeviceIdByOperationId(Guid operationId, CancellationToken cancellationToken) => context.Operations
        .Where(x => x.Id == operationId)
        .Select(x => x.Device!.Id)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<Device?> GetDeviceForOnlineStatus(Guid deviceId, CancellationToken cancellationToken) => context.Devices
        .Where(x => x.Id == deviceId)
        .Include(x => x.Presence)
            .ThenInclude(x => x!.Operation)
        .AsNoTracking()
        .FirstOrDefaultAsync(cancellationToken);

    public Task<Device?> GetDeviceIdByOperationIds(List<Guid> operationIds, CancellationToken cancellationToken) => context.DevicePresence
        .Where(x => operationIds.Any(y => y == x.Operation!.Id))
        .Select(x => x.Device!)
        .AsNoTracking()
        .FirstOrDefaultAsync(cancellationToken);

    public async Task<List<Device>> GetDevicesV2(IReadOnlyCollection<Guid> homeIds, Guid? roomId, int page, int size, CancellationToken cancellationToken)
    {
        var query = context.Devices
            .Where(x => homeIds.Contains(x.HomeReference.HomeId));

        if (roomId.HasValue)
        {
            query = query.Where(x => x.RoomReferenceId == roomId.Value);
        }

        var devices = await query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Skip((page - 1) * size)
            .Take(size)
            .Include(x => x.HomeReference)
            .Include(x => x.Tile)
                .ThenInclude(x => x.SwitchOperation)
            .Include(x => x.Tile)
                .ThenInclude(x => x.DisplayableOperation)
            .Include(x => x.Presence)
                .ThenInclude(x => x!.Operation)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        await LoadDisplayReadings(devices, cancellationToken);
        return devices;
    }

    private async Task LoadDisplayReadings(List<Device> devices, CancellationToken cancellationToken)
    {
        var displays = devices.Where(device => device.Tile.Type == DeviceTileType.Display).ToList();
        var operationIds = displays
            .SelectMany(device => JsonSerializer.Deserialize<DisplayDeviceTileConfiguration>(device.Tile.Configuration, JsonSerializerOptions.Web)!.Readings)
            .Select(reading => reading.OperationId)
            .ToHashSet();
        if (operationIds.Count == 0) return;

        var deviceIds = displays.Select(device => device.Id).ToList();
        var operations = await context.Operations
            .Where(operation => deviceIds.Contains(operation.DeviceId) && operationIds.Contains(operation.Id))
            .Include(operation => operation.Values.OrderByDescending(value => value.ProcessedAtUtc).Take(1))
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        foreach (var device in displays)
            device.Operations = operations.Where(operation => operation.DeviceId == device.Id).ToList();
    }

    public Task<int> CountDevicesForHomesV2(IReadOnlyCollection<Guid> homeIds, Guid? roomId, CancellationToken cancellationToken)
    {
        var query = context.Devices
            .Where(x => homeIds.Contains(x.HomeReference.HomeId));

        if (roomId.HasValue)
        {
            query = query.Where(x => x.RoomReferenceId == roomId.Value);
        }

        return query
            .AsNoTracking()
            .CountAsync(cancellationToken);
    }

    public Task<Dictionary<Guid, DeviceSharingType>> GetDeviceSharingsForUser(Guid userId, List<Guid> deviceIds, CancellationToken cancellationToken)
    {
        if (deviceIds.Count == 0)
        {
            return Task.FromResult(new Dictionary<Guid, DeviceSharingType>());
        }

        return context.DeviceSharings
            .Where(x => x.UserId == userId && deviceIds.Contains(x.DeviceId))
            .AsNoTracking()
            .ToDictionaryAsync(x => x.DeviceId, x => x.SharingType, cancellationToken);
    }

    public Task<List<DeviceSummary>> GetDeviceSummaries(
        IReadOnlyCollection<Guid> homeIds,
        Guid? roomId,
        int page,
        int size,
        CancellationToken cancellationToken)
    {
        var query = context.Devices
            .Where(device => homeIds.Contains(device.HomeReference.HomeId));

        if (roomId.HasValue)
        {
            query = query.Where(device => device.RoomReferenceId == roomId.Value);
        }

        return query
            .OrderBy(device => device.Name)
            .ThenBy(device => device.Id)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(device => new DeviceSummary
            {
                Id = device.Id,
                HomeId = device.HomeReference.HomeId,
                HomeOwnerId = device.HomeReference.OwnerId,
                RoomId = device.RoomReferenceId,
                Name = device.Name,
                Icon = device.Icon,
                CreatedAtUtc = device.CreatedAtUtc,
                UpdatedAtUtc = device.UpdatedAtUtc
            })
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountDeviceSummaries(
        IReadOnlyCollection<Guid> homeIds,
        Guid? roomId,
        CancellationToken cancellationToken)
    {
        var query = context.Devices
            .Where(device => homeIds.Contains(device.HomeReference.HomeId));

        if (roomId.HasValue)
        {
            query = query.Where(device => device.RoomReferenceId == roomId.Value);
        }

        return query.AsNoTracking().CountAsync(cancellationToken);
    }

    public Task<DeviceSummary?> GetDeviceSummary(Guid deviceId, CancellationToken cancellationToken) => context.Devices
        .Where(device => device.Id == deviceId)
        .Select(device => new DeviceSummary
        {
            Id = device.Id,
            HomeId = device.HomeReference.HomeId,
            HomeOwnerId = device.HomeReference.OwnerId,
            RoomId = device.RoomReferenceId,
            Name = device.Name,
            Icon = device.Icon,
            CreatedAtUtc = device.CreatedAtUtc,
            UpdatedAtUtc = device.UpdatedAtUtc
        })
        .AsNoTracking()
        .FirstOrDefaultAsync(cancellationToken);
}

