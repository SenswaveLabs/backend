using MassTransit;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Integration.DataSource.SubscribtionTopic;

namespace Senswave.Devices.Application.Operations.Features.GetOperation;

public class GetOperationHandler(IOperationQueryRepository repository,
    IRequestClient<SubscribtionTopicRequest> topicRequestClient)
    : IQueryHandler<GetOperationQuery, ExtendedOperation>
{
    public async Task<IResult<ExtendedOperation>> Handle(GetOperationQuery request, CancellationToken cancellationToken)
    {
        var operation = await repository.GetOperationWithDevice(request.UserId, request.OperationId, cancellationToken);

        if (operation == null)
        {
            return Result<ExtendedOperation>.Failure([GetOperationError.OperationNotFound]);
        }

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