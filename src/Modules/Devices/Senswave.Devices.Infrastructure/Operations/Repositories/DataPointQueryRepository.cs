using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Operations.Repositories;

namespace Senswave.Devices.Infrastructure.Operations.Repositories;

internal sealed class DataPointQueryRepository(DevicesContext context) : IDataPointQueryRepository
{
    public Task<Guid?> GetDeviceId(Guid dataPointId, CancellationToken cancellationToken) => context.DataPoints
        .Where(x => x.Id == dataPointId && x.Operations.Any())
        .Select(x => (Guid?)x.DeviceId)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<Dictionary<Guid, Guid>> GetDeviceIds(IReadOnlyCollection<Guid> dataPointIds, CancellationToken cancellationToken) => context.DataPoints
        .Where(x => dataPointIds.Contains(x.Id))
        .Where(x => x.Operations.Any())
        .AsNoTracking()
        .ToDictionaryAsync(x => x.Id, x => x.DeviceId, cancellationToken);
}
