using MassTransit;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Integration.DataSource.Topic;

namespace Senswave.Devices.Application.Operations.Features.GetOperation;

public class GetOperationHandler(IOperationQueryRepository repository, IRequestClient<TopicRequest> topicRequestClient)
    : IQueryHandler<GetOperationQuery, ExtendedOperationDto>
{
    public async Task<IResult<ExtendedOperationDto>> Handle(GetOperationQuery request, CancellationToken cancellationToken)
    {
        var operation = await repository.GetOperation(request.UserId, request.OperationId, cancellationToken);

        if (operation == null)
        {
            return Result<ExtendedOperationDto>.Failure([GetOperationError.OperationNotFound]);
        }
        
        // Get the string topic (by id)
        var topicRequest = PrepareRequest(operation.DataReferenceId);
        var topicResponse = await topicRequestClient.GetResponse<TopicResponse>(topicRequest, cancellationToken);

        // Create extendedOperation and return
        var extendedOperation = new ExtendedOperationDto();
        extendedOperation.Operation = operation;

        if (topicResponse.Message.IsFailure())
            extendedOperation.Topic = string.Empty;
        else
            extendedOperation.Topic = topicResponse.Message.Topic;
        
        return Result<ExtendedOperationDto>.Success(extendedOperation);
    }


    private TopicRequest PrepareRequest(Guid subscriptionId)
    {
        return new TopicRequest
        {
            SubscriptionId = subscriptionId
        };
    }
}