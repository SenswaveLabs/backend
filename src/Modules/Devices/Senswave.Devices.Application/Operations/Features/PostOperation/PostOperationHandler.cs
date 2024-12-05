using MassTransit;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Integration.DataSource.CreateSubscription;
using Senswave.Integration.Homes.HomeDataSource;

namespace Senswave.Devices.Application.Operations.Features.PostOperation;

public class PostOperationHandler(
    IOperationAccessService accessService,
    IOperationCommandRepository commandRepository,
    IOperationConfigurationValidator operationValidator,
    IRequestClient<HomeDataSourceRequest> defaultBrokerClient,
    IRequestClient<CreateSubscriptionRequest> subscriptionClient): ICommandHandler<PostOperationCommand, Guid>
{
    
    public async Task<Result<Guid>> Handle(PostOperationCommand request, CancellationToken cancellationToken)
    {
        var canManage = await accessService.CanManageDevice(request.OwnerId, request.DeviceId, cancellationToken);

        if (!canManage)
            return Result<Guid>.Failure(PostOperationErrors.NoAccess);

        var device = await commandRepository.GetDevice(request.DeviceId, cancellationToken);

        if (device is null)
            return Result<Guid>.Failure([PostOperationErrors.DeviceNotFound]);

        var dataSourceRequest = new HomeDataSourceRequest
        {
            HomeId = device.HomeReferenceId
        };

        var defaultBrokerResponse = await defaultBrokerClient.GetResponse<HomeDataSourceResponse>(dataSourceRequest, cancellationToken);

        if (defaultBrokerResponse.Message.IsFailure)
        {
            return Result<Guid>.Failure([PostOperationErrors.BrokerNotFound]);
        }

        var topicRequest = new CreateSubscriptionRequest
        {
            BrokerId = defaultBrokerResponse.Message.DataSourceId,
            Topic = request.Topic
        };

        var subscriptionResponse = await subscriptionClient.GetResponse<CreateSubscriptionResponse>(topicRequest, cancellationToken);
        
        if (subscriptionResponse.Message.IsFailure)
        {
            return Result<Guid>.Failure([PostOperationErrors.BrokerNotFound]);
        }

        var subscriptionId = subscriptionResponse.Message.SubscriptionId;

        var opertationConfigurationValidation = await operationValidator.Validate(request.Type, request.OperationConfiguration);

        if (opertationConfigurationValidation.IsFailure)
            return Result<Guid>.Failure(opertationConfigurationValidation.Errors);

        var operation = new Operation
        {
            Device = device,
            DataSourceReferenceId = subscriptionId,
            IsJsonMatch = request.IsJsonMatch,
            Name = request.Name,
            OperationConfiguration = opertationConfigurationValidation.Data,
            OperationType = request.Type,
            OperationValues = [],

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        var createResult = await commandRepository.CreateOperation(operation, cancellationToken);

        if (!createResult)
            return Result<Guid>.Failure(PostOperationErrors.OperationCreationFailed, createResult.Errors);
       
        return Result<Guid>.Success(operation.Id);
    }
}