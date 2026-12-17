using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Integration.DataSource.CreateSubscription;
using Senswave.Integration.DataSource.DeleteSubscription;
using Senswave.Integration.DataSource.SubscribtionTopic;
using Senswave.Integration.Devices.Events;
using Senswave.Integration.Homes.HomeDataSource;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Application.Operations.Features.UpdateOperation;

public class UpdateOperationHandler(
    OperationFactory factory,
    IOperationAccessService accessService,
    IOperationCommandRepository commandRepository,
    IRequestClient<HomeDataSourceRequest> defaultBrokerClient,
    IRequestClient<SubscribtionTopicRequest> subscriptionClient,
    IRequestClient<CreateSubscriptionRequest> createSubscriptionClient,
    IRequestClient<DeleteSubscriptionRequest> deleteSubscriptionClient,
    ILogger<UpdateOperationHandler> logger,
    IPublishMessageBus messageBus) : ICommandHandler<UpdateOperationCommand>
{
    private const string IsJsonKey = "isJson";
    private const string JsonNamesKey = "jsonNames";
    private const string SaveOnUserActionKey = "saveOnUserAction";

    public async Task<Result> Handle(UpdateOperationCommand request, CancellationToken cancellationToken)
    {
        var canManage = await accessService.CanManage(request.UserId, request.OperationId, cancellationToken);

        if (!canManage)
            return Result.Failure(canManage.Errors);

        var operation = await commandRepository.GetOperationToUpdate(request.OperationId, cancellationToken);

        if (operation is null)
        {
            logger.LogWarning("[User: {userId}] [Operation: {operationId}] Operation not found.",
                request.UserId,
                request.OperationId);
            return Result.Failure(UpdateOperationErrors.OperationNotFound);
        }

        var name = request.Name ?? operation.Name;
        var configuration = UpdatedConfiguration(operation.Configuration, request);

        // Validate the complete operation before a subscription is created in DataSources.
        var validationResult = await factory.Initialize(
            operation.DeviceId,
            Guid.Empty,
            name,
            operation.Type,
            configuration,
            cancellationToken);

        if (validationResult.IsFailure)
            return Result.Failure(validationResult.Errors);

        operation.Name = name;
        operation.Configuration = validationResult.Data.AsOperationEntity().Configuration;

        var subscriptionResult = await ResolveSubscription(operation, request, cancellationToken);

        if (subscriptionResult.IsFailure)
            return Result.Failure(subscriptionResult.Errors);

        var subscription = subscriptionResult.Data;

        var updateResult = await commandRepository.UpdateOperation(operation, subscription?.SubscriptionId, cancellationToken);

        if (updateResult.IsFailure)
        {
            logger.LogWarning("[User: {userId}] [Operation: {operationId}] Failed to update operation.",
                request.UserId,
                request.OperationId);

            if (subscription is not null)
                await CompensateSubscription(subscription, cancellationToken);

            return Result.Failure(updateResult.Errors);
        }

        await messageBus.Publish(new DeviceConfigurationChangedEvent
        {
            DeviceId = operation.DeviceId,
            OperationId = operation.Id,
            ChangeType = DeviceConfigurationChangeType.Operations,
            Change = DeviceChangeKind.Updated
        }, cancellationToken);

        logger.LogInformation("[User: {userId}] [Operation: {operationId}] Operation updated.",
            request.UserId,
            request.OperationId);
        return Result.Success();
    }

    private static JsonObject UpdatedConfiguration(JsonObject current, UpdateOperationCommand request)
    {
        var configuration = current.DeepClone().AsObject();

        if (request.IsJson is not null)
            configuration[IsJsonKey] = request.IsJson.Value;

        // A plain payload has no JSON path, so the old path is dropped when the request does not send one.
        if (request.IsJson is false && request.JsonNames is null)
            configuration[JsonNamesKey] = new JsonArray();

        if (request.JsonNames is not null)
            configuration[JsonNamesKey] = new JsonArray([.. request.JsonNames.Select(x => JsonValue.Create(x))]);

        if (request.SaveOnUserAction is not null)
            configuration[SaveOnUserActionKey] = request.SaveOnUserAction.Value;

        return configuration;
    }

    /// <summary>
    /// Returns the subscription the operation should be linked to, or <c>null</c> when the data point does not change.
    /// </summary>
    private async Task<Result<CreateSubscriptionResponse?>> ResolveSubscription(
        Operation operation,
        UpdateOperationCommand request,
        CancellationToken cancellationToken)
    {
        if (request.DataSourceReferenceId is null && request.Topic is null)
            return Result<CreateSubscriptionResponse?>.Success(null);

        var homeId = operation.Device!.HomeReference.HomeId;

        var brokerResponse = await defaultBrokerClient.GetResponse<HomeDataSourceResponse>(
            new HomeDataSourceRequest { HomeId = homeId },
            cancellationToken);

        if (brokerResponse.Message.IsFailure)
        {
            logger.LogWarning("[User: {userId}] [Home: {homeId}] Default broker not found.", request.UserId, homeId);
            return Result<CreateSubscriptionResponse?>.Failure(UpdateOperationErrors.BrokerNotFound);
        }

        var brokerId = brokerResponse.Message.DataSourceId;

        if (request.DataSourceReferenceId is not null)
        {
            var subscriptionResponse = await subscriptionClient.GetResponse<SubscribtionTopicResponse>(
                new SubscribtionTopicRequest { SubscriptionId = request.DataSourceReferenceId.Value },
                cancellationToken);

            if (subscriptionResponse.Message.IsFailure || subscriptionResponse.Message.BrokerId != brokerId)
            {
                logger.LogWarning("[User: {userId}] [Subscription: {subscriptionId}] Data point not found for broker: {brokerId}.",
                    request.UserId,
                    request.DataSourceReferenceId.Value,
                    brokerId);
                return Result<CreateSubscriptionResponse?>.Failure(UpdateOperationErrors.DataSourceReferenceNotFound);
            }

            // The subscription exists already, so it must not be removed if the update fails.
            return Result<CreateSubscriptionResponse?>.Success(new CreateSubscriptionResponse
            {
                SubscriptionId = request.DataSourceReferenceId.Value,
                Created = false
            });
        }

        var createResponse = await createSubscriptionClient.GetResponse<CreateSubscriptionResponse>(
            new CreateSubscriptionRequest { BrokerId = brokerId, Topic = request.Topic! },
            cancellationToken);

        if (createResponse.Message.IsFailure)
        {
            logger.LogWarning("[User: {userId}] [Operation: {operationId}] Failed to create subscription.",
                request.UserId,
                request.OperationId);
            return Result<CreateSubscriptionResponse?>.Failure(createResponse.Message.Error);
        }

        return Result<CreateSubscriptionResponse?>.Success(createResponse.Message);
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
                logger.LogError("[Subscription: {subscriptionId}] Compensation failed: {error}.", subscription.SubscriptionId, response.Message.Error);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "[Subscription: {subscriptionId}] Compensation request failed.", subscription.SubscriptionId);
        }
    }
}
