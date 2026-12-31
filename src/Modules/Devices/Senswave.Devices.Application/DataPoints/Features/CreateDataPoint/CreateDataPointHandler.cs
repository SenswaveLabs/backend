using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Integration.DataSource.CreateSubscription;
using Senswave.Integration.Homes.HomeDataSource;

namespace Senswave.Devices.Application.DataPoints.Features.CreateDataPoint;

public class CreateDataPointHandler(
    IDeviceAccessService accessService,
    IDataPointCommandRepository repository,
    IRequestClient<HomeDataSourceRequest> dataSourceClient,
    IRequestClient<CreateSubscriptionRequest> subscriptionClient,
    ILogger<CreateDataPointHandler> logger) : ICommandHandler<CreateDataPointCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateDataPointCommand request, CancellationToken cancellationToken)
    {
        var canManage = await accessService.CanManageHome(request.UserId, request.HomeId, cancellationToken);

        if (!canManage)
            return Result<Guid>.Failure(canManage.Errors);

        var dataSource = await dataSourceClient.GetResponse<HomeDataSourceResponse>(
            new HomeDataSourceRequest { HomeId = request.HomeId },
            cancellationToken);

        if (dataSource.Message.IsFailure)
        {
            logger.LogWarning("[HomeId: {HomeId}] Home has no data source.", request.HomeId);
            return Result<Guid>.Failure(CreateDataPointErrors.BrokerNotFound);
        }

        var subscription = await subscriptionClient.GetResponse<CreateSubscriptionResponse>(
            new CreateSubscriptionRequest { BrokerId = dataSource.Message.DataSourceId, Topic = request.Topic },
            cancellationToken);

        if (subscription.Message.IsFailure)
        {
            logger.LogWarning("[HomeId: {HomeId}] [Error: {Error}] Failed to create data point.", request.HomeId, subscription.Message.Error.Code);
            return Result<Guid>.Failure(subscription.Message.Error);
        }

        var dataPointId = subscription.Message.SubscriptionId;
        var created = await repository.CreateDataPoint(dataPointId, cancellationToken);

        if (created.IsFailure)
            return Result<Guid>.Failure(created.Errors);

        logger.LogInformation("[HomeId: {HomeId}] [DataPointId: {DataPointId}] Created data point.", request.HomeId, dataPointId);
        return Result<Guid>.Success(dataPointId);
    }
}
