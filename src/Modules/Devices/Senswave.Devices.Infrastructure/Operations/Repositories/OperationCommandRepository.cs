using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Dashboards.Extensions;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Extensions;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.ValueObjects;

namespace Senswave.Devices.Infrastructure.Operations.Repositories;

internal sealed class OperationCommandRepository(
    DevicesContext context,
    ILogger<OperationCommandRepository> logger) : IOperationCommandRepository
{
    public async Task<bool> UpdateOperationsWithValue(List<Operation> operations, CancellationToken cancellationToken)
    {
        using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            context.Operations.UpdateRange(operations);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "Failed to commit changes for operation list update.");
            return false;
        }
    }

    public async Task<bool> UpdateOperationWithValue(Operation operation, OperationValue operationValue, CancellationToken cancellationToken)
    {
        using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            operation.Values.Add(operationValue);

            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "[Operation: {operationId}] Failed to commit changes.", operation.Id);
            return false;
        }
    }

    public async Task<Result> CreateOperation(Guid deviceId, Operation operation, CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {

            var dataReference = await context.DataReferences
                .Where(x => x.DataSourceDataReferenceId == operation.DataReferenceId)
                .FirstOrDefaultAsync(cancellationToken);

            if (dataReference is null)
            {
                dataReference = new DataSourceDataReference
                {
                    DeviceId = deviceId,
                    DataSourceDataReferenceId = operation.DataReferenceId!.Value,
                };

                await context.DataReferences.AddAsync(dataReference, cancellationToken);
            }
            else
            {
                if (dataReference.DeviceId != deviceId)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return Result.Failure(Error.Conflict("DataSourceReferenceAlreadyInUse", "The topic is already in use by another device operation. Topics cannot be shared."));
                }
            }

            operation.DataReference = dataReference;
            await context.Operations.AddAsync(operation, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "[Device: {deviceId}] Failed to commit changes for new operation.", deviceId);
            return Result.Failure(Error.ServerError("TransactionError", "Unexpected error occurred. Please try again."));
        }
    }

    public async Task<Result> DeleteOperation(Guid operationId, CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var operation = await context.Operations
                .Include(x => x.DataReference)
                .FirstOrDefaultAsync(x => x.Id == operationId, cancellationToken);

            if (operation is null)
                return Result.Success();

            var isUsed = await context.Operations
                .Where(x => x.DataReferenceId == operation.DataReferenceId)
                .CountAsync(cancellationToken);

            if (isUsed > 1)
            {
                context.Operations.Remove(operation);
            }
            else
            {
                context.Operations.Remove(operation);

                if (operation.DataReference is not null)
                    context.DataReferences.Remove(operation.DataReference);
            }

            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "[Operation: {operationId}] Failed to commit changes.", operationId);
            return Result.Failure(Error.ServerError("TransactionError", "Unexpected error occurred. Please try again."));
        }
    }

    public async Task<Result<DeletedOperationModel>> DeleteOperationWithDependents(Guid operationId, CancellationToken cancellationToken)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var operation = await context.Operations
                .FirstOrDefaultAsync(x => x.Id == operationId, cancellationToken);

            if (operation is null)
                return Result<DeletedOperationModel>.Failure(Error.NotFound("OperationNotFound", "Operation not found."));

            var device = await context.Devices
                .Include(x => x.HomeReference)
                .Include(x => x.Tile)
                .Include(x => x.Presence)
                .Include(x => x.Dashboards)
                .FirstAsync(x => x.Id == operation.DeviceId, cancellationToken);

            var widgets = await context.Widgets
                .Where(x => x.OperationId == operationId)
                .ToListAsync(cancellationToken);

            var widgetIds = widgets.Select(x => x.Id).ToList();

            var changedDashboards = device.Dashboards
                .Where(dashboard => dashboard.RemoveWidgets(widgetIds))
                .ToList();

            changedDashboards.ForEach(dashboard => dashboard.UpdatedAtUtc = DateTime.UtcNow);

            var deviceChanged = device.RemoveOperations([operationId]);

            // The tile and the presence stop using the operation first; otherwise the database would delete them with it.
            await context.SaveChangesAsync(cancellationToken);

            context.Widgets.RemoveRange(widgets);
            context.Operations.Remove(operation);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result<DeletedOperationModel>.Success(new DeletedOperationModel
            {
                DeviceId = device.Id,
                HomeId = device.HomeReference.HomeId,
                Operation = new OperationIdentityModel { Id = operation.Id, Name = operation.Name },
                DeletedWidgetIds = widgetIds,
                ChangedDashboardIds = [.. changedDashboards.Select(dashboard => dashboard.Id)],
                DeviceChanged = deviceChanged
            });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "[Operation: {operationId}] Failed to delete operation with its dependents.", operationId);
            return Result<DeletedOperationModel>.Failure(Error.ServerError("TransactionError", "Unexpected error occurred. Please try again."));
        }
    }

    public async Task<List<Operation>> UnlinkSubscriptions(IReadOnlyCollection<Guid> subscriptionIds, CancellationToken cancellationToken)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        var references = await context.DataReferences
            .Where(x => subscriptionIds.Contains(x.DataSourceDataReferenceId))
            .ToListAsync(cancellationToken);

        var referenceIds = references.Select(x => x.Id).ToList();

        var operations = await context.Operations
            .Where(x => x.DataReferenceId != null && referenceIds.Contains(x.DataReferenceId.Value))
            .ToListAsync(cancellationToken);

        // The operations are unlinked first; otherwise the database would delete them with their reference.
        foreach (var operation in operations)
        {
            operation.DataReference = null;
            operation.DataReferenceId = null;
            operation.UpdatedAtUtc = DateTime.UtcNow;
        }

        await context.SaveChangesAsync(cancellationToken);

        context.DataReferences.RemoveRange(references);
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return operations;
    }

    public Task<Device?> GetDevice(Guid deviceId, CancellationToken cancellationToken) => context.Devices
        .Where(x => x.Id == deviceId)
        .Include(x => x.HomeReference)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<DataSourceDataReference?> GetDataSourceDataReference(Guid subscriptionId, CancellationToken cancellationToken) => context.DataReferences
        .Where(x => x.DataSourceDataReferenceId == subscriptionId)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<List<Operation>> GetOperationsByReference(Guid dataSourceReferenceId, CancellationToken cancellationToken) => context.Operations
        .Where(o => o.DataReferenceId != null && o.DataReference!.DataSourceDataReferenceId == dataSourceReferenceId)
        .Include(o => o.Device)
        .ThenInclude(d => d!.HomeReference)
        .Include(o => o.Values)
        .ToListAsync(cancellationToken);

    public Task<Operation?> GetOperation(Guid operationId, CancellationToken cancellationToken) => context.Operations
        .Include(x => x.DataReference)
        .Include(o => o.Device)
        .ThenInclude(d => d!.HomeReference)
        .Include(x => x.Values)
        .FirstOrDefaultAsync(x => x.Id == operationId, cancellationToken);
}
