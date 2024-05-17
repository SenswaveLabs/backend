using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Repositories;

namespace Senswave.Devices.Infrastructure.Operations.Repositories;

internal class ConsumerOperationRepository(DevicesContext context) : IConsumersOperationRepository
{
    public Task<List<Operation>> GetOperationsBySubscribtionWithDevice(Guid subscribtionId, CancellationToken cancellationToken)
        => context.Operations
        .Where(o => o.DataSourceReferenceId == subscribtionId)
        .Include(o => o.Device)
        .Include(o => o.OperationValues)
        .ToListAsync(cancellationToken);

    public Task SaveUpdatesOnOperations(List<Operation> operations, CancellationToken cancellationToken)
    {
        context.Operations.UpdateRange(operations);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task<List<Operation>> GetOperationsByDevice(Guid userId, Guid deviceId, int pageNo, int size, CancellationToken cancellationToken) 
        => context.Operations
            .Where(x => x.Device.OwnerId == userId)
            .Where(o => o.Device.Id == deviceId)
            .Include(o => o.OperationValues)
            .OrderBy(o => o.Name)
            .Skip((pageNo - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

    public Task<Operation?> GetOperation(Guid userId, Guid operationId, CancellationToken cancellationToken) 
        => context.Operations
            .Where(x => x.Device.OwnerId == userId)
            .Where(x => x.Id == operationId)
            .FirstOrDefaultAsync(cancellationToken);
}

