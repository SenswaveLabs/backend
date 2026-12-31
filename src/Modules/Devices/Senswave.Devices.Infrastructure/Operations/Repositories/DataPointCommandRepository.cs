using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Operations.Repositories;

namespace Senswave.Devices.Infrastructure.Operations.Repositories;

internal sealed class DataPointCommandRepository(
    DevicesContext context,
    ILogger<DataPointCommandRepository> logger) : IDataPointCommandRepository
{
    public async Task<Result> CreateDataPoint(Guid dataPointId, CancellationToken cancellationToken)
    {
        try
        {
            // An existing topic gives an existing data point, which keeps its device.
            await context.Database.ExecuteSqlAsync(
                $@"INSERT INTO ""Devices"".""DataPoints"" (""Id"") VALUES ({dataPointId}) ON CONFLICT (""Id"") DO NOTHING",
                cancellationToken);

            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[DataPointId: {DataPointId}] Failed to create data point.", dataPointId);
            return Result.Failure(Error.ServerError("TransactionError", "Unexpected error occurred. Please try again."));
        }
    }
}
