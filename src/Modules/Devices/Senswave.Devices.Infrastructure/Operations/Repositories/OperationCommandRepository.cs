using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Errors;
using Senswave.Devices.Domain.Operations.Repositories;

namespace Senswave.Devices.Infrastructure.Operations.Repositories;

internal sealed class OperationCommandRepository(
    DevicesContext context,
    ILogger<OperationCommandRepository> logger) : IOperationCommandRepository
{
    public async Task<Result> SaveValues(IReadOnlyCollection<OperationValue> values, CancellationToken cancellationToken)
    {
        try
        {
            context.OperationValues.AddRange(values);
            await context.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[OperationIds: {OperationIds}] Failed to save operation values.",
                string.Join(", ", values.Select(value => value.OperationId)));
            return Result.Failure(OperationValueErrors.FailedToSave);
        }
    }

    public async Task<Result> CreateOperation(Guid deviceId, Operation operation, CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {

            var dataPoint = await context.DataPoints
                .Where(x => x.Id == operation.DataPointId)
                .FirstOrDefaultAsync(cancellationToken);

            if (dataPoint is null)
            {
                dataPoint = new DataPoint
                {
                    Id = operation.DataPointId!.Value,
                    DeviceId = deviceId,
                };

                await context.DataPoints.AddAsync(dataPoint, cancellationToken);
            }
            else
            {
                if (dataPoint.DeviceId != deviceId)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return Result.Failure(Error.Conflict("DataSourceReferenceAlreadyInUse", "The topic is already in use by another device operation. Topics cannot be shared."));
                }
            }

            operation.DataPoint = dataPoint;
            await context.Operations.AddAsync(operation, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "[DeviceId: {DeviceId}] Failed to commit changes for new operation.", deviceId);
            return Result.Failure(Error.ServerError("TransactionError", "Unexpected error occurred. Please try again."));
        }
    }

    public async Task<Result> UpdateOperation(Operation operation, Guid? dataPointId, CancellationToken cancellationToken)
    {
        using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            if (dataPointId is not null)
            {
                var dataPoint = await context.DataPoints
                    .Where(x => x.Id == dataPointId.Value)
                    .FirstOrDefaultAsync(cancellationToken);

                if (dataPoint is null)
                {
                    dataPoint = new DataPoint
                    {
                        Id = dataPointId.Value,
                        DeviceId = operation.DeviceId,
                    };

                    await context.DataPoints.AddAsync(dataPoint, cancellationToken);
                }
                else if (dataPoint.DeviceId != operation.DeviceId)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return Result.Failure(Error.Conflict("DataSourceReferenceAlreadyInUse", "The topic is already in use by another device operation. Topics cannot be shared."));
                }

                operation.DataPoint = dataPoint;
            }

            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "[OperationId: {OperationId}] Failed to commit changes for operation update.", operation.Id);
            return Result.Failure(Error.ServerError("TransactionError", "Unexpected error occurred. Please try again."));
        }
    }

    public async Task<Result> DeleteOperation(Guid operationId, CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var operation = await context.Operations
                .Include(x => x.DataPoint)
                .FirstOrDefaultAsync(x => x.Id == operationId, cancellationToken);

            if (operation is null)
                return Result.Success();

            var isUsed = await context.Operations
                .Where(x => x.DataPointId == operation.DataPointId)
                .CountAsync(cancellationToken);

            if (isUsed > 1)
            {
                context.Operations.Remove(operation);
            }
            else
            {
                context.Operations.Remove(operation);

                if (operation.DataPoint is not null)
                    context.DataPoints.Remove(operation.DataPoint);
            }

            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "[OperationId: {OperationId}] Failed to commit changes.", operationId);
            return Result.Failure(Error.ServerError("TransactionError", "Unexpected error occurred. Please try again."));
        }
    }

    public Task<Device?> GetDevice(Guid deviceId, CancellationToken cancellationToken) => context.Devices
        .Where(x => x.Id == deviceId)
        .Include(x => x.HomeReference)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<DataPoint?> GetDataPoint(Guid dataPointId, CancellationToken cancellationToken) => context.DataPoints
        .Where(x => x.Id == dataPointId)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<List<Operation>> GetOperationsByDataPoint(Guid dataPointId, CancellationToken cancellationToken) => context.Operations
        .Where(o => o.DataPointId == dataPointId)
        .Include(o => o.Device)
        .ThenInclude(d => d!.HomeReference)
        .ToListAsync(cancellationToken);

    public Task<Operation?> GetOperation(Guid operationId, CancellationToken cancellationToken) => context.Operations
        .Include(o => o.Device)
        .ThenInclude(d => d!.HomeReference)
        .FirstOrDefaultAsync(x => x.Id == operationId, cancellationToken);
}
