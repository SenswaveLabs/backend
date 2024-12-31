using MassTransit;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Integration.DataSource.SubscribtionTopic;

namespace Senswave.Devices.Application.Operations.Features.DisplayOperation;

public class DisplayOperationHandler(
    IOperationAccessService accessService,
    IOperationQueryRepository repository,
    IRequestClient<SubscribtionTopicRequest> topicRequestClient) : IQueryHandler<DisplayOperationQuery, ExtendedOperationModel>
{
    public async Task<Result<ExtendedOperationModel>> Handle(DisplayOperationQuery request, CancellationToken cancellationToken)
    {
        var canDisplay = await accessService.CanDisplay(request.UserId, request.OperationId, cancellationToken);

        if (!canDisplay)
            return Result<ExtendedOperationModel>.Failure(canDisplay.Errors);

        var operation = await repository.GetOperation(request.OperationId, cancellationToken);

        if (operation is null)
            return Result<ExtendedOperationModel>.Failure([DisplayOperationError.OperationNotFound]);

        var topicRequest = new SubscribtionTopicRequest
        {
            SubscriptionId = operation.DataReference.DataSourceDataReferenceId
        };

        var topicResponse = await topicRequestClient.GetResponse<SubscribtionTopicResponse>(topicRequest, cancellationToken);

        if (topicResponse.Message.IsFailure)
            return Result<ExtendedOperationModel>.Failure([DisplayOperationError.TopicNotFound]);

        var extendedOperation = new ExtendedOperationModel
        {
            Operation = operation,
            Topic = topicResponse.Message.Topic
        };

        return Result<ExtendedOperationModel>.Success(extendedOperation);
    }
}