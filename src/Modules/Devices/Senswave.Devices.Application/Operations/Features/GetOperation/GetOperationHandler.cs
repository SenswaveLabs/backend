using MassTransit;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Integration.DataSource.Topic;

namespace Senswave.Devices.Application.Operations.Features.GetOperation;

public class GetOperationHandler(IOperationQueryRepository repository, 
    IRequestClient<SubscribtionTopicRequest> topicRequestClient)
    : IQueryHandler<GetOperationQuery, ExtendedOperation>
{
    public async Task<IResult<ExtendedOperation>> Handle(GetOperationQuery request, CancellationToken cancellationToken)
    {
        //TODO: Think of mayby reworking it to just return operation and make request in Api controller ?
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

        // Create extendedOperation and return
        var extendedOperation = new ExtendedOperation
        {
            Operation = operation
        };

        if (topicResponse.Message.IsFailure)
            extendedOperation.Topic = string.Empty;
        else
            extendedOperation.Topic = topicResponse.Message.Topic;
        
        return Result<ExtendedOperation>.Success(extendedOperation);
    }
}