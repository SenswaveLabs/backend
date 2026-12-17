using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Integration.DataSource.BrokerSubscriptions;
using Senswave.Integration.Homes.HomeDataSource;

namespace Senswave.Devices.Application.Operations.Features.GetDataPoints;

public class GetDataPointsHandler(
    IOperationAccessService accessService,
    IDeviceQueryRepository deviceRepository,
    IOperationQueryRepository operationRepository,
    IRequestClient<HomeDataSourceRequest> homeDataSourceClient,
    IRequestClient<BrokerSubscriptionsRequest> subscriptionsClient,
    ILogger<GetDataPointsHandler> logger) : IQueryHandler<GetDataPointsQuery, List<DataPoint>>
{
    // Error code sent by the Homes module when the home has no data source.
    private const string DataSourceNotSetCode = "DataSourceNotSet";

    public async Task<Result<List<DataPoint>>> Handle(GetDataPointsQuery request, CancellationToken cancellationToken)
    {
        var canManage = await accessService.CanManageDevice(request.UserId, request.DeviceId, cancellationToken);

        if (!canManage)
            return Result<List<DataPoint>>.Failure(canManage.Errors);

        var homeId = await deviceRepository.GetHomeIdByDevice(request.DeviceId, cancellationToken);

        if (homeId == Guid.Empty)
        {
            logger.LogWarning("[User: {userId}] [Device: {deviceId}] Device not found.", request.UserId, request.DeviceId);
            return Result<List<DataPoint>>.Failure(GetDataPointsErrors.DeviceNotFound);
        }

        var dataSourceResponse = await homeDataSourceClient.GetResponse<HomeDataSourceResponse>(
            new HomeDataSourceRequest { HomeId = homeId }, cancellationToken);

        if (dataSourceResponse.Message.IsFailure && dataSourceResponse.Message.Error.Code == DataSourceNotSetCode)
        {
            logger.LogInformation("[User: {userId}] [Home: {homeId}] Home has no data source, returning no data points.", request.UserId, homeId);
            return Result<List<DataPoint>>.Success([]);
        }

        if (dataSourceResponse.Message.IsFailure)
        {
            logger.LogWarning("[User: {userId}] [Home: {homeId}] Failed to get the home data source.", request.UserId, homeId);
            return Result<List<DataPoint>>.Failure(dataSourceResponse.Message.Error);
        }

        var subscriptionsResponse = await subscriptionsClient.GetResponse<BrokerSubscriptionsResponse>(
            new BrokerSubscriptionsRequest { BrokerId = dataSourceResponse.Message.DataSourceId }, cancellationToken);

        if (subscriptionsResponse.Message.IsFailure)
        {
            logger.LogError("[User: {userId}] [DataSource: {dataSourceId}] Failed to get subscriptions.",
                request.UserId, dataSourceResponse.Message.DataSourceId);
            return Result<List<DataPoint>>.Failure(GetDataPointsErrors.DataPointsNotLoaded);
        }

        var subscriptions = subscriptionsResponse.Message.Subscriptions;
        var references = await operationRepository.GetDataReferences(
            [.. subscriptions.Select(x => x.SubscriptionId)], cancellationToken);

        var dataPoints = subscriptions
            .Select(subscription => ToDataPoint(subscription, references, request.DeviceId))
            .ToList();

        logger.LogInformation("[User: {userId}] [Device: {deviceId}] Found {count} data points.",
            request.UserId, request.DeviceId, dataPoints.Count);
        return Result<List<DataPoint>>.Success(dataPoints);
    }

    private static DataPoint ToDataPoint(BrokerSubscription subscription, List<DataSourceDataReference> references, Guid deviceId)
    {
        var subscriptionReferences = references
            .Where(x => x.DataSourceDataReferenceId == subscription.SubscriptionId)
            .ToList();

        var deviceReferences = subscriptionReferences
            .Where(x => x.DeviceId == deviceId)
            .ToList();

        var usage = (deviceReferences.Count, subscriptionReferences.Count) switch
        {
            ( > 0, _) => DataPointUsage.ThisDevice,
            (_, > 0) => DataPointUsage.OtherDevice,
            _ => DataPointUsage.Free
        };

        return new DataPoint
        {
            DataSourceReferenceId = subscription.SubscriptionId,
            Topic = subscription.Topic,
            CreatedAtUtc = subscription.CreatedAtUtc,
            Usage = usage,
            OperationIds = [.. deviceReferences.SelectMany(x => x.Operations).Select(x => x.Id)]
        };
    }
}
