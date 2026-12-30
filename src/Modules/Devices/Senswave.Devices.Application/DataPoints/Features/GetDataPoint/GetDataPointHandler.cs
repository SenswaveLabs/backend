using Senswave.Devices.Domain.Operations.Errors;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Integration.DataSource.SubscribtionTopic;

namespace Senswave.Devices.Application.DataPoints.Features.GetDataPoint;

public class GetDataPointHandler(
    IDataPointAccessService accessService,
    IDataPointQueryRepository repository,
    IRequestClient<SubscribtionTopicRequest> topicRequestClient,
    ILogger<GetDataPointHandler> logger) : IQueryHandler<GetDataPointQuery, DataPointModel>
{
    public async Task<Result<DataPointModel>> Handle(GetDataPointQuery request, CancellationToken cancellationToken)
    {
        var subscription = await topicRequestClient.GetResponse<SubscribtionTopicResponse>(
            new SubscribtionTopicRequest { SubscriptionId = request.DataPointId },
            cancellationToken);

        if (subscription.Message.IsFailure)
        {
            logger.LogWarning("[DataPointId: {DataPointId}] Data point not found.", request.DataPointId);
            return Result<DataPointModel>.Failure(DataPointErrors.NotFound);
        }

        var dataSourceId = subscription.Message.BrokerId;
        var canDisplay = await accessService.CanDisplay(request.UserId, request.DataPointId, dataSourceId, cancellationToken);

        if (!canDisplay)
            return Result<DataPointModel>.Failure(canDisplay.Errors);

        var dataPoint = new DataPointModel
        {
            Id = request.DataPointId,
            Topic = subscription.Message.Topic,
            DataSourceId = dataSourceId,
            DeviceId = await repository.GetDeviceId(request.DataPointId, cancellationToken)
        };

        logger.LogInformation("[DataPointId: {DataPointId}] Retrieved data point details.", request.DataPointId);
        return Result<DataPointModel>.Success(dataPoint);
    }
}
