using MassTransit;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.ShareDevices.Entites;
using Senswave.Devices.Domain.ShareDevices.Services;
using Senswave.Integration.DataSource.SubscribtionTopic;

namespace Senswave.Devices.Application.Operations.Features.GetOperation;

public class GetOperationHandler(IOperationQueryRepository repository,
    IRequestClient<SubscribtionTopicRequest> topicRequestClient,
    ISharingService sharingService)
    : IQueryHandler<GetOperationQuery, ExtendedOperation>
{
    public async Task<Result<ExtendedOperation>> Handle(GetOperationQuery request, CancellationToken cancellationToken)
    {
        var operation = await repository.GetOperationWithDevice(request.OperationId, cancellationToken);

        if (operation == null || ! await sharingService.CheckPrivilege(operation.DeviceId,
                request.UserId, operation.Device.OwnerId, DeviceSharingType.Get, cancellationToken))
            return Result<ExtendedOperation>.Failure([GetOperationError.OperationNotFound]);

        // Get the string topic (by id)
        var topicResponse = await topicRequestClient.GetResponse<SubscribtionTopicResponse>(new SubscribtionTopicRequest
        {
            SubscriptionId = operation.DataSourceReferenceId
        }, cancellationToken);


        if (topicResponse.Message.IsFailure)
        {
            return Result<ExtendedOperation>.Failure([GetOperationError.TopicNotFound]);
        }

        var extendedOperation = new ExtendedOperation
        {
            Operation = operation,
            Topic = topicResponse.Message.Topic
        };

        return Result<ExtendedOperation>.Success(extendedOperation);
    }
}