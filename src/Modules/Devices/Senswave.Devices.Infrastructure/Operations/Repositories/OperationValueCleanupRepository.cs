using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Repositories;

namespace Senswave.Devices.Infrastructure.Operations.Repositories;

internal sealed class OperationValueCleanupRepository(DevicesContext context) : IOperationCleanupRepository
{
    public Task<List<Guid>> GetOperationIds(CancellationToken cancellationToken) => context.Operations
        .Select(operation => operation.Id)
        .ToListAsync(cancellationToken);

    public Task<int> RemoveValuesOverLimit(Guid operationId, int maxValues, CancellationToken cancellationToken) => NewestFirst(operationId)
        .Skip(maxValues)
        .ExecuteDeleteAsync(cancellationToken);

    public Task<int> RemoveOldValues(Guid operationId, DateTime olderThanUtc, int minValues, CancellationToken cancellationToken) => NewestFirst(operationId)
        .Skip(minValues)
        .Where(value => value.ProcessedAtUtc < olderThanUtc)
        .ExecuteDeleteAsync(cancellationToken);

    private IQueryable<OperationValue> NewestFirst(Guid operationId) => context.OperationValues
        .Where(value => value.OperationId == operationId)
        .OrderByDescending(value => value.ProcessedAtUtc)
        .ThenByDescending(value => value.Id);
}
