using MassTransit;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.ShareDevices.Entites;
using Senswave.Devices.Domain.ShareDevices.Services;
using Senswave.Integration.DataSource.CreateSubscription;
using Senswave.Integration.Homes.HomeDefaultBroker;

namespace Senswave.Devices.Application.Operations.Features.PostOperation;

public class PostOperationHandler(IOperationCommandRepository commandRepository,
    IDevicesQueryRepository deviceRepository,
    IOperationConfigurationValidator operationValidator,
    IRequestClient<DefaultBrokerRequest> defaultBrokerClient,
    IRequestClient<CreateSubscriptionRequest> subscriptionClient,
    ISharingService sharingService
    ): ICommandHandler<PostOperationCommand, Guid>
{
    
    public async Task<Result<Guid>> Handle(PostOperationCommand request, CancellationToken cancellationToken)
    {
        var isOperationValid = await operationValidator.Validate(request.Type, request.OperationConfiguration);

        if (isOperationValid.IsFailure)
        {
            return Result<Guid>.Failure((Error[])isOperationValid.Errors);
        }

        request.OperationConfiguration = isOperationValid.Data;

        var device = await deviceRepository.GetDevice(request.DeviceId, cancellationToken);

        if (device is null || ! await sharingService.CheckPrivilege(device.Id,
                request.OwnerId, device.OwnerId, DeviceSharingType.Manage, cancellationToken))
            return Result<Guid>.Failure([PostOperationErrors.DeviceNotFound]);
        
        var defaultBrokerResponse = await defaultBrokerClient
            .GetResponse<DefaultBrokerResponse>(new DefaultBrokerRequest
            {
                UserId = request.OwnerId,
                HomeId = device.HomeReferenceId
            }, cancellationToken);

        if (defaultBrokerResponse.Message.IsFailure)
        {
            return Result<Guid>.Failure([PostOperationErrors.BrokerNotFound]);
        }

        // Get SubscriptionId from DataSource
        var subscriptionResponse = await subscriptionClient
            .GetResponse<CreateSubscriptionResponse>(new CreateSubscriptionRequest
            {
                BrokerId = defaultBrokerResponse.Message.DataSourceId,
                Topic = request.Topic
            }, cancellationToken);
        
        if (subscriptionResponse.Message.IsFailure)
        {
            return Result<Guid>.Failure([PostOperationErrors.BrokerNotFound]);
        }

        var subscriptionId = subscriptionResponse.Message.SubscriptionId;

        var operation = new Operation
        {
            Device = device,
            DataSourceReferenceId = subscriptionId,
            IsJsonMatch = request.IsJsonMatch,
            Name = request.Name,
            OperationConfiguration = request.OperationConfiguration,
            OperationType = request.Type,
            OperationValues = [],

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        // Save the operation to database
        await commandRepository.CreateAndSaveOperation(operation, cancellationToken);

        return Result<Guid>.Success(operation.Id);
    }
}