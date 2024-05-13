using MassTransit;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.ValueObjects;
using Senswave.Integration.DataSource.Subscription;
using Senswave.Integration.Homes.DefaultBrokerId;



namespace Senswave.Devices.Application.Operations.Features.PostOperation;

public class PostOperationHandler(IOperationCommandRepository commandRepository,
    IRequestClient<DefaultBrokerRequest> defaultBrokerClient,
    IRequestClient<SubscriptionRequest> subscriptionClient
    ): ICommandHandler<PostOperationCommand, Guid>
{
    
    public async Task<IResult<Guid>> Handle(PostOperationCommand request, CancellationToken cancellationToken)
    {
        // Get Default Broker from Homes modules
        var defaultBrokerResponse = await
            defaultBrokerClient.GetResponse<DefaultBrokerResponse>(PrepareDefaultBrokerRequest(request.HomeId, request.OwnerId),
                cancellationToken);

        if (defaultBrokerResponse.Message.IsFailure())
        {
            return Result<Guid>.Failure([PostOperationErrors.HomeNotFound]);
        }

        var brokerId = defaultBrokerResponse.Message.DefaultBrokerId;

        if (brokerId == Guid.Empty)
        {
            return Result<Guid>.Failure([PostOperationErrors.BrokerNotFound]);
        }
        
        // Get SubscriptionId from DataSource
        var subscriptionResponse = await subscriptionClient.GetResponse<SubscriptionResponse>(
                PrepareSubscriptionRequest(brokerId, request.OwnerId, request.Topic), cancellationToken);
        
        if (subscriptionResponse.Message.IsFailure())
        {
            return Result<Guid>.Failure([PostOperationErrors.BrokerNotFound]);
        }

        var subscriptionId = subscriptionResponse.Message.SubscriptionId;
        
        // Create operation from received data
        var operation = CreateOperation(request, subscriptionId);
        
        // Save the operation to database
        await commandRepository.CreateAndSaveOperation(operation, cancellationToken);

        return Result<Guid>.Success(operation.Id);
    }


    private Operation CreateOperation(PostOperationCommand command, Guid subscriptionId)
    {
        return new Operation
        {
            DataReferenceId = subscriptionId,

            HomeId = command.HomeId,
            IsJsonMatch = command.IsJsonMatch,
            Name = command.Name,
            OperationConfiguration = command.OperationConfiguration,
            OperationType = command.Type,
            OperationValues = new List<OperationValue>(),
            OwnerId = command.OwnerId,

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };
    } 
    
    private SubscriptionRequest PrepareSubscriptionRequest(Guid brokerId, Guid ownerId, string topic)
    {
        return new SubscriptionRequest
        {
            BrokerId = brokerId,
            OwnerId = ownerId,
            Topic = topic
        };
    }
    
    private DefaultBrokerRequest PrepareDefaultBrokerRequest(Guid homeId, Guid ownerId)
    {
        return new DefaultBrokerRequest
        {
            HomeId = homeId,
            UserId = ownerId
        };
    }
}