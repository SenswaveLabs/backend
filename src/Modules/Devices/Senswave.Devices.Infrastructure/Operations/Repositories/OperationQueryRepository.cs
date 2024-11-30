using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Repositories;

namespace Senswave.Devices.Infrastructure.Operations.Repositories;

internal class OperationRepository(DevicesContext context) : IOperationQueryRepository
{
    public Task<Operation?> GetOperation(Guid operationId, CancellationToken cancellationToken)
        => context.Operations
        .Where(o => o.Id == operationId)
        .Include(x => x.Device)
        .AsNoTracking()
        .FirstOrDefaultAsync(cancellationToken);

    public Task<Operation?> GetOperation(Guid userId, Guid operationId, CancellationToken cancellationToken)
        => context.Operations
        .Where(o => o.Device.OwnerId == userId)
        .Where(o => o.Id == operationId)
        .AsNoTracking()
        .FirstOrDefaultAsync(cancellationToken);

    public Task<List<Operation>> GetOperations(Guid deviceId, int page, int size, CancellationToken cancellationToken)
        => context.Operations
        .Where(x => x.Device.Id == deviceId)
        .Skip((page-1) * size)
        .Take(size)
        .AsNoTracking()
        .ToListAsync(cancellationToken);

    public Task<Operation?> GetOperationWithDevice(Guid operationId, CancellationToken cancellationToken)
        => context.Operations
        .Include(o => o.Device)
        .Where(o => o.Id == operationId)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<Operation?> GetOperationWithDeviceTracked(Guid operationId, CancellationToken cancellationToken)
        => context.Operations
            .Include(o => o.Device)
            .Where(o => o.Id == operationId)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IList<Device>> GetOperationsDevices(ISet<Guid> operationIds, CancellationToken cancellationToken)
        => await context.Operations
            .Where(x => operationIds.Contains(x.Id))
            .Include(x => x.Device)
            .Select(x => x.Device)
            .ToListAsync(cancellationToken);

    public async Task<IList<Operation>> GetOperationsByIds(ISet<Guid> operationIds, CancellationToken cancellationToken)
        => await context.Operations
            .Where(x => operationIds.Contains(x.Id))
            .ToListAsync(cancellationToken);


}
