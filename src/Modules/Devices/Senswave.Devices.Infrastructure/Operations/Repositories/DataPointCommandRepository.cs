using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Operations.Repositories;

namespace Senswave.Devices.Infrastructure.Operations.Repositories;

internal sealed class DataPointCommandRepository(
    DevicesContext context,
    ILogger<DataPointCommandRepository> logger) : IDataPointCommandRepository
{
    public async Task<Result<List<UnlinkedOperation>>> Unlink(IReadOnlyCollection<Guid> dataPointIds, CancellationToken cancellationToken)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var operations = await context.Operations
                .Where(x => x.DataPointId != null && dataPointIds.Contains(x.DataPointId.Value))
                .Select(x => new UnlinkedOperation(x.Id, x.DeviceId))
                .ToListAsync(cancellationToken);

            // The foreign key of the operations sets their data point to null.
            await context.DataPoints
                .Where(x => dataPointIds.Contains(x.Id))
                .ExecuteDeleteAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
            return Result<List<UnlinkedOperation>>.Success(operations);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "[DataPointIds: {DataPointIds}] Failed to unlink operations.",
                string.Join(", ", dataPointIds));
            return Result<List<UnlinkedOperation>>.Failure(Error.ServerError("TransactionError", "Unexpected error occurred. Please try again."));
        }
    }
}
