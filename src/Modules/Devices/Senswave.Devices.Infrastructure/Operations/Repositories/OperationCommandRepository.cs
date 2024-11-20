using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.ValueObjects;

namespace Senswave.Devices.Infrastructure.Operations.Repositories;

internal class OperationCommandRepository(
    DevicesContext context, 
    ILogger<OperationCommandRepository> logger) : IOperationCommandRepository
{
    public Task<List<Operation>> GetOperationsByReference(Guid dataSourceReferenceId, CancellationToken cancellationToken) => context.Operations
        .Where(o => o.DataSourceReferenceId == dataSourceReferenceId)
        .Include(o => o.Device)
        .Include(o => o.OperationValues)
        .ToListAsync(cancellationToken);

    public Task<Operation?> GetOperation(Guid operationId, CancellationToken cancellationToken) => context.Operations
        .FirstOrDefaultAsync(x => x.Id == operationId, cancellationToken);

    public async Task<bool> UpdateOperations(List<Operation> operations, CancellationToken cancellationToken)
    {
        using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            context.Operations.UpdateRange(operations);
            await context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "Failed to commit changes for operation list update.");
            return false;
        }
    }

    public async Task<bool> UpdateOperationWithValue(Operation operation, string value, CancellationToken cancellationToken)
    {
        using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var operationValue = new OperationValue
            {
                Operation = operation,
                Value = value,
                ProcessedAtUtc = DateTime.UtcNow
            };

            operation.OperationValues.Add(operationValue);

            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "[Operation: {operationId}] Failed to commit changes.");
            return false;
        }
    }

    public Task CreateAndSaveOperation(Operation operation, CancellationToken cancellationToken)
    {
        context.Operations.Add(operation);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task UpdateAndSaveOperation(Operation operation, CancellationToken cancellationToken)
    {
        context.Attach(operation);
        context.Entry(operation).State = EntityState.Modified;
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task UpdateAndSaveOperation(Operation operation, OperationValue operationValue, CancellationToken cancellationToken)
    {
        context.Attach(operation);
        operation.OperationValues.Add(operationValue);
        context.Operations.Update(operation);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task RemoveOperation(Operation operation, CancellationToken cancellationToken)
    {
        context.Operations.Remove(operation);
        return context.SaveChangesAsync(cancellationToken);
    }
}