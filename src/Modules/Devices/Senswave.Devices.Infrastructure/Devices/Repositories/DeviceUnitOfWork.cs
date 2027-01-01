using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Application.Devices.Services;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Infrastructure.Persistence;

namespace Senswave.Devices.Infrastructure.Devices.Repositories;

internal sealed class DeviceUnitOfWork(DevicesContext context)
    : EfUnitOfWork<DevicesContext>(context), IDeviceUnitOfWork
{
    public async Task<Result<Device>> LockDevice(Guid deviceId, CancellationToken cancellationToken)
    {
        var locked = await Context.Database
            .SqlQuery<int>($@"SELECT 1 AS ""Value"" FROM ""Devices"".""Devices"" WHERE ""Id"" = {deviceId} FOR NO KEY UPDATE")
            .ToListAsync(cancellationToken);

        if (locked.Count == 0)
            return Result<Device>.Failure(DeviceAccessErrors.DeviceNotFound);

        var device = await Context.Devices
            .Where(x => x.Id == deviceId)
            .Include(x => x.Operations)
                .ThenInclude(x => x.Widgets)
            .Include(x => x.Tile)
                .ThenInclude(x => x.SwitchOperation)
            .Include(x => x.Tile)
                .ThenInclude(x => x.DisplayableOperation)
            .Include(x => x.Presence)
            .Include(x => x.Dashboards)
            .AsSplitQuery()
            .FirstAsync(cancellationToken);

        return Result<Device>.Success(device);
    }
}
