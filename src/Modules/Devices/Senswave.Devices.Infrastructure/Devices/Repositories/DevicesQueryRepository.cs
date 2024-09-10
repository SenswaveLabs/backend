using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Repositories;

namespace Senswave.Devices.Infrastructure.Devices.Repositories;

internal class DevicesQueryRepository(DevicesContext context) : IDevicesQueryRepository
{
    public Task<List<Device>> GetDevicesWithOperations(Guid userId, Guid homeId, int page, int size, CancellationToken cancellation) 
        => context.Devices
        .Where(x => x.OwnerId == userId)
        .Where(x => x.HomeReferenceId == homeId)
        .Include(x => x.StateOperation)
        .ThenInclude(x => x!.OperationValues)
        .OrderBy(x => x.View.Name)
        .Skip((page - 1) * size)
        .Take(size)
        .AsNoTracking()
        .ToListAsync(cancellation);

    public Task<Device?> GetDeviceWithOperation(Guid userId, Guid deviceId, CancellationToken cancellationToken) 
        => context.Devices
            .Where(d => d.OwnerId == userId && d.Id == deviceId)
            .Include(d => d.StateOperation)
            .ThenInclude(s => s!.OperationValues)
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

    public Task<Device?> GetDeviceByName(Guid userId, Guid homeId, string name, CancellationToken cancellationToken) 
        => context.Devices
            .FirstOrDefaultAsync(x => x.OwnerId == userId && x.HomeReferenceId == homeId && x.View.Name == name, cancellationToken);

    public Task<int> CountDevicesForHome(Guid homeId, CancellationToken cancellationToken) 
        => context.Devices
            .CountAsync(x => x.HomeReferenceId == homeId, cancellationToken);

    public async Task<Device?> GetDevice(Guid userId, Guid deviceId, CancellationToken cancellationToken)
    {
        return await context.Devices
            .FirstOrDefaultAsync(x => x.OwnerId == userId && x.Id == deviceId, cancellationToken);
    }

    public async Task<Device?> GetWholeDevice(Guid userId, Guid deviceId, CancellationToken cancellationToken)
    {
        return await context.Devices
            .Where(x => x.OwnerId == userId && x.Id == deviceId)
            .Include(x => x.StateOperation)
            .Include(x => x.Operations)
            .Include(x => x.Dashboards)
            .FirstOrDefaultAsync(cancellationToken);

    }
}
