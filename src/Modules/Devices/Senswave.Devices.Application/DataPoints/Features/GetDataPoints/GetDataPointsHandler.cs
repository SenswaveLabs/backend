using Senswave.Devices.Application.DataPoints.Features.GetDataPoint;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Integration.DataSource.Subscriptions;
using Senswave.Integration.Homes.HomeDataSource;

namespace Senswave.Devices.Application.DataPoints.Features.GetDataPoints;

public class GetDataPointsHandler(
    IDeviceAccessService accessService,
    IDataPointQueryRepository repository,
    IRequestClient<HomeDataSourceRequest> dataSourceClient,
    IRequestClient<SubscriptionsRequest> subscriptionsClient,
    ILogger<GetDataPointsHandler> logger) : IQueryHandler<GetDataPointsQuery, GetDataPointsModel>
{
    public async Task<Result<GetDataPointsModel>> Handle(GetDataPointsQuery request, CancellationToken cancellationToken)
    {
        var canManage = await accessService.CanManageHome(request.UserId, request.HomeId, cancellationToken);

        if (!canManage)
            return Result<GetDataPointsModel>.Failure(canManage.Errors);

        var dataSource = await dataSourceClient.GetResponse<HomeDataSourceResponse>(
            new HomeDataSourceRequest { HomeId = request.HomeId },
            cancellationToken);

        if (dataSource.Message.IsFailure)
        {
            logger.LogInformation("[HomeId: {HomeId}] Home has no data source, so it has no data points.", request.HomeId);
            return Result<GetDataPointsModel>.Success(new GetDataPointsModel { Page = request.Page, PageSize = request.Size });
        }

        var dataSourceId = dataSource.Message.DataSourceId;
        var response = await subscriptionsClient.GetResponse<SubscriptionsResponse>(
            new SubscriptionsRequest { BrokerId = dataSourceId, Page = request.Page, Size = request.Size },
            cancellationToken);
        var subscriptions = response.Message.Items;

        var deviceIds = await repository.GetDeviceIds([.. subscriptions.Select(x => x.Id)], cancellationToken);

        var dataPoints = subscriptions.Select(x => new DataPointModel
        {
            Id = x.Id,
            Topic = x.Topic,
            DataSourceId = dataSourceId,
            DeviceId = deviceIds.TryGetValue(x.Id, out var deviceId) ? deviceId : null
        });

        logger.LogInformation("[HomeId: {HomeId}] [Count: {Count}] Retrieved data points.", request.HomeId, subscriptions.Count);
        return Result<GetDataPointsModel>.Success(new GetDataPointsModel
        {
            Items = [.. dataPoints],
            Page = request.Page,
            PageSize = request.Size,
            TotalCount = response.Message.TotalCount
        });
    }
}
