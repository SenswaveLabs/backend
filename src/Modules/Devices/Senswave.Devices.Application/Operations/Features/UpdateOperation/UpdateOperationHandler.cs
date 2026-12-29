using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Integration.DataSource.SubscribtionTopic;
using Senswave.Integration.Devices.Events;
using Senswave.Integration.Homes.HomeDataSource;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Application.Operations.Features.UpdateOperation;

public class UpdateOperationHandler(
    TimeProvider timeProvider,
    OperationFactory factory,
    IOperationAccessService accessService,
    IOperationCommandRepository commandRepository,
    IRequestClient<HomeDataSourceRequest> defaultBrokerClient,
    IRequestClient<SubscribtionTopicRequest> subscriptionClient,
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
            logger.LogWarning("[UserId: {UserId}] [OperationId: {OperationId}] Operation not found.",
                request.UserId,
                request.OperationId);
            return Result.Failure(UpdateOperationErrors.OperationNotFound);
        }

        var name = request.Name ?? operation.Name;
        var configuration = UpdatedConfiguration(operation.Configuration, request);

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

        var referenceResult = await ResolveDataSourceReference(operation, request, cancellationToken);

        if (referenceResult.IsFailure)
            return Result.Failure(referenceResult.Errors);

        var updateResult = await commandRepository.UpdateOperation(operation, referenceResult.Data, cancellationToken);

        if (updateResult.IsFailure)
        {
            logger.LogWarning("[UserId: {UserId}] [OperationId: {OperationId}] Failed to update operation.",
                request.UserId,
                request.OperationId);
            return Result.Failure(updateResult.Errors);
        }

        await messageBus.Publish(new DeviceConfigurationChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            DeviceId = operation.DeviceId,
            OperationId = operation.Id,
            ChangeType = DeviceConfigurationChangeType.Operations,
            Change = DeviceChangeKind.Updated
        }, cancellationToken);

        logger.LogInformation("[UserId: {UserId}] [OperationId: {OperationId}] Operation updated.",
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
    /// Returns the existing data point the operation should be linked to, or <c>null</c> when it does not change.
    /// No subscription is created here; the data point must already exist on the home's broker.
    /// </summary>
    private async Task<Result<Guid?>> ResolveDataSourceReference(
        Operation operation,
        UpdateOperationCommand request,
        CancellationToken cancellationToken)
    {
        if (request.DataReferenceId is null)
            return Result<Guid?>.Success(null);

        var homeId = operation.Device!.HomeReference.HomeId;

        var brokerResponse = await defaultBrokerClient.GetResponse<HomeDataSourceResponse>(
            new HomeDataSourceRequest { HomeId = homeId },
            cancellationToken);

        if (brokerResponse.Message.IsFailure)
        {
            logger.LogWarning("[UserId: {UserId}] [HomeId: {HomeId}] Default broker not found.", request.UserId, homeId);
            return Result<Guid?>.Failure(UpdateOperationErrors.BrokerNotFound);
        }

        var brokerId = brokerResponse.Message.DataSourceId;

        var subscriptionResponse = await subscriptionClient.GetResponse<SubscribtionTopicResponse>(
            new SubscribtionTopicRequest { SubscriptionId = request.DataReferenceId.Value },
            cancellationToken);

        if (subscriptionResponse.Message.IsFailure || subscriptionResponse.Message.BrokerId != brokerId)
        {
            logger.LogWarning("[UserId: {UserId}] [SubscriptionId: {SubscriptionId}] [BrokerId: {BrokerId}] Data point not found for broker.",
                request.UserId,
                request.DataReferenceId.Value,
                brokerId);
            return Result<Guid?>.Failure(UpdateOperationErrors.DataSourceReferenceNotFound);
        }

        return Result<Guid?>.Success(request.DataReferenceId.Value);
    }
}
