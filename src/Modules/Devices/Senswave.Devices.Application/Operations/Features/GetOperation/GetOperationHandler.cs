using MassTransit;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Integration.DataSource.SubscribtionTopic;

namespace Senswave.Devices.Application.Operations.Features.GetOperation;

public class GetOperationHandler(
    IOperationAccessService accessService, 
    IOperationQueryRepository repository,
    IRequestClient<SubscribtionTopicRequest> topicRequestClient) : IQueryHandler<GetOperationQuery, ExtendedOperation>
{
    public async Task<Result<ExtendedOperation>> Handle(GetOperationQuery request, CancellationToken cancellationToken)
    {
        var canDisplay = await accessService.CanDisplay(request.UserId, request.OperationId, cancellationToken);

        if (!canDisplay)
            return Result<ExtendedOperation>.Failure(canDisplay.Errors);

        var operation = await repository.GetOperation(request.OperationId, cancellationToken);

        if (operation is null)
            return Result<ExtendedOperation>.Failure([GetOperationError.OperationNotFound]);

        var topicRequest = new SubscribtionTopicRequest
        {
            SubscriptionId = operation.DataReference.DataSourceDataReferenceId
        };

        var topicResponse = await topicRequestClient.GetResponse<SubscribtionTopicResponse>(topicRequest, cancellationToken);

        if (topicResponse.Message.IsFailure)
            return Result<ExtendedOperation>.Failure([GetOperationError.TopicNotFound]);
        
        var extendedOperation = new ExtendedOperation
        {
            Operation = operation,
            Topic = topicResponse.Message.Topic
        };

        return Result<ExtendedOperation>.Success(extendedOperation);
    }
}