using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Errors;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Infrastructure.Operations.Extensions;

namespace Senswave.Devices.Infrastructure.Operations.Repositories;

internal sealed class OperationRepository(DevicesContext context) : IOperationQueryRepository
{
    public Task<Operation?> GetOperation(Guid operationId, CancellationToken cancellationToken) => context.Operations
        .Where(o => o.Id == operationId)
        .Include(x => x.Device!)
            .ThenInclude(d => d.HomeReference)
        .AsNoTracking()
        .FirstOrDefaultAsync(cancellationToken);

    public async Task<Result<OperationValue>> GetLastValue(Guid operationId, CancellationToken cancellationToken)
    {
        var value = await context.OperationValues
            .Where(x => x.OperationId == operationId)
            .OrderByDescending(x => x.ProcessedAtUtc)
            .ThenByDescending(x => x.Id)
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

        return value is null
            ? Result<OperationValue>.Failure(OperationValueErrors.NoValues)
            : Result<OperationValue>.Success(value);
    }

    public Task<List<OperationValue>> GetLastValues(IReadOnlyCollection<Guid> operationIds, CancellationToken cancellationToken) => context.Operations
        .Where(x => operationIds.Contains(x.Id))
        .SelectLastValues()
        .ToListAsync(cancellationToken);

    public Task<List<OperationValue>> GetValues(Guid operationId, int page, int size, CancellationToken cancellationToken) => context.OperationValues
        .Where(x => x.OperationId == operationId)
        .OrderByDescending(x => x.ProcessedAtUtc)
        .ThenByDescending(x => x.Id)
        .Skip((page - 1) * size)
        .Take(size)
        .AsNoTracking()
        .ToListAsync(cancellationToken);

    public Task<int> CountValues(Guid operationId, CancellationToken cancellationToken) => context.OperationValues
        .Where(x => x.OperationId == operationId)
        .CountAsync(cancellationToken);

    public Task<List<Operation>> GetOperations(Guid deviceId, int page, int size, CancellationToken cancellationToken) => context.Operations
        .Where(x => x.Device!.Id == deviceId)
        .OrderBy(x => x.Name)
        .ThenBy(x => x.Id)
        .Skip((page - 1) * size)
        .Take(size)
        .AsNoTracking()
        .ToListAsync(cancellationToken);

    public Task<List<Operation>> GetOperationsByIds(ISet<Guid> operationIds, CancellationToken cancellationToken) => context.Operations
        .Where(x => operationIds.Contains(x.Id))
        .ToListAsync(cancellationToken);

    public async Task<bool> AreOperationsInHome(Guid homeId, IReadOnlyCollection<Guid> operationIds, CancellationToken cancellationToken)
    {
        var count = await context.Operations
            .Where(x => operationIds.Contains(x.Id))
            .Where(x => x.Device!.HomeReference.HomeId == homeId)
            .CountAsync(cancellationToken);

        return count == operationIds.Count;
    }

    public Task<bool> OperationHasWidget(Guid operationId, CancellationToken cancellationToken) => context.Widgets
        .Where(x => x.Operation!.Id == operationId)
        .AnyAsync(cancellationToken);

    public Task<Guid> GetDeviceIdByOperationId(Guid operationId, CancellationToken cancellationToken) => context.Operations
        .Where(x => x.Id == operationId)
        .Select(x => x.Device!.Id)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<int> CountOperationsByDevice(Guid deviceId, CancellationToken cancellationToken) => context.Operations
        .Where(x => x.Device!.Id == deviceId)
        .CountAsync(cancellationToken);
}
