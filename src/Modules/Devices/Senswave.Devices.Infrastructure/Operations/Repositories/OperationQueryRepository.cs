using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Repositories;

namespace Senswave.Devices.Infrastructure.Operations.Repositories;

internal class OperationQueryRepository(DevicesContext context): IOperationQueryRepository
{
    public Task<List<Operation>> GetOperationsToHome(Guid userId, Guid homeId, int pageNo, int size, CancellationToken cancellationToken)
    {
        return context.Operations
            .Where(o => o.OwnerId == userId && o.HomeId == homeId)
            .Include(o => o.OperationValues)
            .OrderBy(o =>o.Name)
            .Skip((pageNo - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);
    }

    public Task<Operation?> GetOperation(Guid userId, Guid operationId, CancellationToken cancellationToken)
    {
        return context.Operations
            .Where(x => x.OwnerId == userId && x.Id == operationId)
            .FirstOrDefaultAsync(cancellationToken);
    }
}