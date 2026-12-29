using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Devices.Options;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Integration.DataSource.CreateSubscription;
using Senswave.Integration.DataSource.DeleteSubscription;
using Senswave.Integration.Devices.Events;
using Senswave.Integration.Homes.HomeDataSource;

namespace Senswave.Devices.Application.Operations.Features.CreateOperation;

public class CreateOperationHandler(
    TimeProvider timeProvider,
    OperationFactory factory,
    IOperationAccessService accessService,
    IOperationQueryRepository queryRepository,
    IOperationCommandRepository commandRepository,
    IOptions<DevicesOptions> options,
    IRequestClient<HomeDataSourceRequest> defaultBrokerClient,
    IRequestClient<CreateSubscriptionRequest> subscriptionClient,
    IRequestClient<DeleteSubscriptionRequest> deleteSubscriptionClient,
    ILogger<CreateOperationHandler> logger,
    IPublishMessageBus messageBus) : ICommandHandler<CreateOperationCommand, Operation>
{

    public async Task<Result<Operation>> Handle(CreateOperationCommand request, CancellationToken cancellationToken)
    {
        var canManage = await accessService.CanManageDevice(request.UserId, request.DeviceId, cancellationToken);

        if (!canManage)
            return Result<Operation>.Failure(canManage.Errors);

        var device = await commandRepository.GetDevice(request.DeviceId, cancellationToken);

        if (device is null)
        {
            logger.LogWarning("[UserId: {UserId}] [DeviceId: {DeviceId}] Device not found.", request.UserId, request.DeviceId);
            return Result<Operation>.Failure(CreateOperationErrors.DeviceNotFound);
        }

        var dataSourceRequest = new HomeDataSourceRequest
        {
            HomeId = device.HomeReference.HomeId
        };

        var defaultBrokerResponse = await defaultBrokerClient
            .GetResponse<HomeDataSourceResponse>(dataSourceRequest, cancellationToken);

        if (defaultBrokerResponse.Message.IsFailure)
        {
            logger.LogWarning("[UserId: {UserId}] [HomeId: {HomeId}] Default broker not found for home.", request.UserId, device.HomeReference.HomeId);
            return Result<Operation>.Failure(CreateOperationErrors.BrokerNotFound);
        }

        // Validate the complete operation definition before creating an external
        // subscription. The data-reference value is irrelevant to factory validation.
        var validationResult = await factory.Initialize(
            request.DeviceId,
            Guid.Empty,
            request.Name,
            request.Type,
            request.Configuration,
            cancellationToken);

        if (validationResult.IsFailure)
            return Result<Operation>.Failure(validationResult.Errors);

        var operationsCount = await queryRepository.CountOperationsByDevice(request.DeviceId, cancellationToken);

        if (options.Value.Limits.OperationsPerDevice <= operationsCount)
        {
            logger.LogWarning("[UserId: {UserId}] [DeviceId: {DeviceId}] Operations limit reached for device.", request.UserId, request.DeviceId);
            return Result<Operation>.Failure(CreateOperationErrors.OperationsLimitReached);
        }

        var topicRequest = new CreateSubscriptionRequest
        {
            BrokerId = defaultBrokerResponse.Message.DataSourceId,
            Topic = request.Topic
        };

        var subscriptionResponse = await subscriptionClient
            .GetResponse<CreateSubscriptionResponse>(topicRequest, cancellationToken);

        if (subscriptionResponse.Message.IsFailure)
        {
            logger.LogWarning("[UserId: {UserId}] [DeviceId: {DeviceId}] Failed to create subscription for device.", request.UserId, request.DeviceId);
            return Result<Operation>.Failure(subscriptionResponse.Message.Error);
        }

        var initializationResult = await factory
            .Initialize(request.DeviceId, subscriptionResponse.Message.SubscriptionId, request.Name, request.Type, request.Configuration, cancellationToken);

        if (initializationResult.IsFailure)
        {
            logger.LogWarning("[UserId: {UserId}] [DeviceId: {DeviceId}] Failed to initialize operation for device.", request.UserId, request.DeviceId);
            await CompensateSubscription(subscriptionResponse.Message, cancellationToken);
            return Result<Operation>.Failure(initializationResult.Errors);
        }

        var operation = initializationResult.Data.AsOperationEntity();

        var createResult = await commandRepository.CreateOperation(
            request.DeviceId,
            operation,
            cancellationToken);

        if (!createResult)
        {
            logger.LogError("[UserId: {UserId}] [DeviceId: {DeviceId}] Failed to create operation for device.", request.UserId, request.DeviceId);
            await CompensateSubscription(subscriptionResponse.Message, cancellationToken);
            return Result<Operation>.Failure(createResult.Errors);
        }

        await messageBus.Publish(new DeviceConfigurationChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            DeviceId = request.DeviceId,
            OperationId = operation.Id,
            ChangeType = DeviceConfigurationChangeType.Operations,
            Change = DeviceChangeKind.Created
        }, cancellationToken);

        logger.LogInformation("[UserId: {UserId}] [DeviceId: {DeviceId}] Successfully created operation for device.", request.UserId, request.DeviceId);
        return Result<Operation>.Success(operation);
    }

    private async Task CompensateSubscription(CreateSubscriptionResponse subscription, CancellationToken cancellationToken)
    {
        if (!subscription.Created)
            return;

        try
        {
            var response = await deleteSubscriptionClient.GetResponse<DeleteSubscriptionResponse>(
                new DeleteSubscriptionRequest { SubscriptionId = subscription.SubscriptionId }, cancellationToken);
            if (response.Message.IsFailure)
                logger.LogError("[SubscriptionId: {SubscriptionId}] [Error: {Error}] Subscription compensation failed.", subscription.SubscriptionId, response.Message.Error);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "[SubscriptionId: {SubscriptionId}] Subscription compensation request failed.", subscription.SubscriptionId);
        }
    }
}
