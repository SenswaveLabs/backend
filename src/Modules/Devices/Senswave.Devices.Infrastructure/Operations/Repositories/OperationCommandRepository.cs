using Microsoft.EntityFrameworkCore;
using Npgsql;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Errors;
using Senswave.Devices.Domain.Operations.Repositories;

namespace Senswave.Devices.Infrastructure.Operations.Repositories;

internal sealed class OperationCommandRepository(
    DevicesContext context,
    ILogger<OperationCommandRepository> logger) : IOperationCommandRepository
{
    private static readonly Error DataPointInUse = Error.Conflict("DataSourceReferenceAlreadyInUse",
        "The topic is already in use by another device operation. Topics cannot be shared.");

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
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            await AssignDataPoint(operation.DataPointId!.Value, deviceId, cancellationToken);
            await context.Operations.AddAsync(operation, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex) when (IsDataPointInUse(ex))
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure(DataPointInUse);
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
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            if (dataPointId is not null)
            {
                await AssignDataPoint(dataPointId.Value, operation.DeviceId, cancellationToken);
                operation.DataPointId = dataPointId;
            }

            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex) when (IsDataPointInUse(ex))
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure(DataPointInUse);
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
        try
        {
            var operation = await context.Operations
                .FirstOrDefaultAsync(x => x.Id == operationId, cancellationToken);

            if (operation is null)
                return Result.Success();

            context.Operations.Remove(operation);
            await context.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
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

    // Tracked, because a new value points to its operation and saving it would insert an untracked operation again.
    public Task<List<Operation>> GetOperationsWithWidgets(IReadOnlyCollection<Guid> operationIds, CancellationToken cancellationToken) => context.Operations
        .Where(x => operationIds.Contains(x.Id))
        .Include(x => x.Widgets)
        .ToListAsync(cancellationToken);

    /// <summary>
    /// Gives the data point to the device. The foreign key of the operations rejects this when an operation of
    /// another device uses the data point.
    /// </summary>
    private Task<int> AssignDataPoint(Guid dataPointId, Guid deviceId, CancellationToken cancellationToken) => context.Database
        .ExecuteSqlAsync($@"
            INSERT INTO ""Devices"".""DataPoints"" (""Id"", ""DeviceId"") VALUES ({dataPointId}, {deviceId})
            ON CONFLICT (""Id"") DO UPDATE SET ""DeviceId"" = EXCLUDED.""DeviceId""", cancellationToken);

    private static bool IsDataPointInUse(Exception exception) => (exception as PostgresException ?? exception.InnerException) is PostgresException
    {
        SqlState: PostgresErrorCodes.ForeignKeyViolation,
        ConstraintName: "FK_Operations_DataPoints_DataPointId"
    };
}
