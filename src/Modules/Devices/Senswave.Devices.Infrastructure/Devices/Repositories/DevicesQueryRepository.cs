using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Repositories;

namespace Senswave.Devices.Infrastructure.Devices.Repositories;

internal class DevicesQueryRepository(DevicesContext context) : IDevicesQueryRepository
{
    public Task<List<Device>> GetDevicesWithOperations(Guid userId, Guid homeId, int page, int size, CancellationToken cancellation) 
        => context.Devices
        .Where(x => x.OwnerId == userId)
        .Where(x => x.HomeId == homeId)
        .Include(x => x.StateOperation)
        .ThenInclude(x => x.OperationValues)
        .OrderBy(x => x.View.Name)
        .Skip((page - 1) * size)
        .Take(size)
        .AsNoTracking()
        .ToListAsync(cancellation);
}
