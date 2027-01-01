using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Errors;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Integration.Homes.HomeByDataSource;

namespace Senswave.Devices.Application.Operations.Services;

public class DataPointAccessService(
    IDataPointQueryRepository repository,
    IDeviceAccessService deviceAccessService,
    IRequestClient<HomeByDataSourceRequest> homeClient,
    ILogger<DataPointAccessService> logger) : IDataPointAccessService
{
    public async Task<Result> CanDisplay(Guid userId, Guid dataPointId, Guid dataSourceId, CancellationToken cancellationToken)
    {
        var deviceId = await repository.GetDeviceId(dataPointId, cancellationToken);

        if (deviceId is not null)
            return await deviceAccessService.CanDisplay(userId, deviceId.Value, DataPointErrors.NotFound, cancellationToken);

        return await CanManageHome(userId, dataSourceId, cancellationToken);
    }

    private async Task<Result> CanManageHome(Guid userId, Guid dataSourceId, CancellationToken cancellationToken)
    {
        var response = await homeClient.GetResponse<HomeByDataSourceResponse>(
            new HomeByDataSourceRequest { DataSourceId = dataSourceId },
            cancellationToken);

        if (response.Message.HomeId is null)
        {
            logger.LogWarning("[DataSourceId: {DataSourceId}] No home uses the data source.", dataSourceId);
            return Result.Failure(DataPointErrors.NotFound);
        }

        return await deviceAccessService.CanManageHome(userId, response.Message.HomeId.Value, DataPointErrors.NotFound, cancellationToken);
    }
}
