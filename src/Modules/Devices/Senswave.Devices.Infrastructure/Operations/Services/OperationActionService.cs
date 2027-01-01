using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Integration.DataTransfer.MessageOperationProcessed;
using Senswave.Integration.DataTransfer.PublishMessageToDevice;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Infrastructure.Operations.Services;

internal sealed class OperationActionService(
    OperationFactory factory,
    IPublishMessageBus bus,
    IOperationCommandRepository commandRepository,
    IOperationQueryRepository queryRepository,
    IRequestClient<PublishMessageToDeviceRequest> requestClient,
    ILogger<OperationActionService> logger) : IOperationActionService
{
    #region Error

    private static readonly Error AssemblingError = Error.Failure("FailedToAssembleMessage", "Failed to assemble the message payload.");

    private static readonly Error FailedToFindOperation = Error.Failure("FailedToFindOperation", "Failed to find the operation.");

    private static readonly Error OperationNotLinked = Error.Conflict("OperationNotLinked", "Operation is not linked to a data point.");

    private static readonly Error FailedToPublishMessage = Error.Failure("FailedToPublishMessage", "Failed to publish message to the broker.");

    private static readonly Error FailedToProcessMessage = Error.Failure("FailedToProcessMessage", "Failed to process the incoming message.");

    private static readonly Error FailedToCreateOperationForCreatingPayload = Error.ServerError("FailedToCreateOperationForCreatingPayload", "Failed to create operation for payload generation.");

    #endregion

    public async Task<Result<List<Guid>>> IncomingOperationActionProcessing(Guid dataPointId, string payload, CancellationToken cancellationToken)
    {
        var operations = await commandRepository.GetOperationsByDataPoint(dataPointId, cancellationToken);

        var values = new List<OperationValue>();
        var processedOperations = new List<ProcessedOperationTriggerAutomationEvent>();

        foreach (var operation in operations)
        {
            var operationImplementation = factory.Create(operation);

            if (operationImplementation.IsFailure)
            {
                logger.LogCritical("[OperationId: {OperationId}] Failed to create operation implementation when processing payload.",
                    operation.Id);
                continue;
            }

            var result = operationImplementation.Data.ProcessPayload(payload);

            if (result.IsSuccess)
            {
                values.Add(result.Data);

                processedOperations.Add(new ProcessedOperationTriggerAutomationEvent
                {
                    HomeId = operation.Device!.HomeReference.HomeId,
                    OperationId = operation.Id,
                    Value = result.Data.Value.DeepClone(),
                });
            }
        }

        var saveResult = await commandRepository.SaveValues(values, cancellationToken);

        if (saveResult.IsFailure)
        {
            logger.LogError("[SubscriptionId: {SubscriptionId}] Failed to process message.",
                dataPointId);
            return Result<List<Guid>>.Failure(FailedToProcessMessage);
        }

        foreach (var value in processedOperations)
        {
            await bus.Publish(value, cancellationToken);
        }

        var operationIds = operations
            .Select(x => x.Id)
            .ToList();

        logger.LogInformation("[SubscriptionId: {SubscriptionId}] [Count: {Count}] Successfully processed message for operations.",
            dataPointId, operationIds.Count);

        return Result<List<Guid>>.Success(operationIds);
    }

    public async Task<Result<OperationAssembledModel>> OperationActionWithEvent(
        Guid operationId,
        JsonValue value,
        CancellationToken cancellationToken)
    {
        var sendingResult = await OperationAction(operationId, value, cancellationToken);

        if (!sendingResult)
        {
            logger.LogError("[OperationId: {OperationId}] Failed to send message to device.", operationId);
            return sendingResult;
        }

        if (!sendingResult.Data.SendEvents)
        {
            logger.LogInformation("[OperationId: {OperationId}] Successfully sent updates to device without events.",
                operationId);

            return sendingResult;
        }

        try
        {
            var operation = await queryRepository.GetOperation(operationId, cancellationToken);

            if (operation is null)
            {
                logger.LogWarning("[OperationId: {OperationId}] Failed to send updates, but operation was sent to device.",
                    operationId);
                return Result<OperationAssembledModel>.Success(sendingResult.Data);
            }

            var processedEvent = new ProcessedOperationTriggerAutomationEvent
            {
                OperationId = operationId,
                HomeId = operation.Device?.HomeReference?.HomeId ?? Guid.Empty,
                Value = sendingResult.Data.Value.Value.DeepClone(),
            };

            await bus.Publish(processedEvent, cancellationToken);

            logger.LogInformation("[OperationId: {OperationId}] Successfully sent updates to device.",
                operationId);

            return Result<OperationAssembledModel>.Success(sendingResult.Data);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[OperationId: {OperationId}] Failed to send updates, but operation was sent to device.",
                operationId);
            return Result<OperationAssembledModel>.Success(sendingResult.Data);
        }
    }

    private async Task<Result<OperationAssembledModel>> OperationAction(
        Guid operationId,
        JsonValue value,
        CancellationToken cancellationToken)
    {
        try
        {
            var operation = await commandRepository.GetOperation(operationId, cancellationToken);

            if (operation is null)
            {
                logger.LogWarning("[OperationId: {OperationId}] Failed to load operation.", operationId);
                return Result<OperationAssembledModel>.Failure(FailedToFindOperation);
            }

            return await OperationAction(operation, value, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[OperationId: {OperationId}] Failed to load operation.", operationId);
            return Result<OperationAssembledModel>.Failure(FailedToPublishMessage);
        }
    }

    public async Task<Result<OperationAssembledModel>> OperationAction(
        Operation operation,
        JsonValue value,
        CancellationToken cancellationToken)
    {
        var operationId = operation.Id;

        try
        {
            if (operation.DataPointId is not { } dataPointId)
            {
                logger.LogWarning("[OperationId: {OperationId}] Operation has no data point.", operationId);
                return Result<OperationAssembledModel>.Failure(OperationNotLinked);
            }

            var operationImplementationResult = factory.Create(operation);

            if (operationImplementationResult.IsFailure)
            {
                logger.LogCritical("[OperationId: {OperationId}] Failed to create operation implementation when creating payload.", operationId);
                return Result<OperationAssembledModel>.Failure(FailedToCreateOperationForCreatingPayload);
            }

            var operationImplementation = operationImplementationResult.Data;

            var assemblingResult = operationImplementation.CreatePayload(value);

            if (!assemblingResult)
            {
                logger.LogError("[OperationId: {OperationId}] Failed to assemble message.", operationId);
                return Result<OperationAssembledModel>.Failure(AssemblingError);
            }

            var publishMessageEvent = new PublishMessageToDeviceRequest()
            {
                DataPointId = dataPointId,
                Payload = assemblingResult.Data.Payload.ToString(),
            };

            var published = await requestClient.GetResponse<PublishMessageToDeviceResponse>(publishMessageEvent, cancellationToken);

            if (published.Message.IsFailure)
            {
                logger.LogError("[OperationId: {OperationId}] Failed to send message to device.", operationId);
                return Result<OperationAssembledModel>.Failure(FailedToPublishMessage, [published.Message.Error]);
            }

            var saveOperationValueOnUserAction = operationImplementation.Configuration.SaveOnUserAction;

            if (saveOperationValueOnUserAction)
            {
                logger.LogInformation("[OperationId: {OperationId}] Using data persistence on action.", operationId);

                await commandRepository.SaveValues([assemblingResult.Data.Value], cancellationToken);
                assemblingResult.Data.SendEvents = true;
            }

            logger.LogInformation("[OperationId: {OperationId}] Successfully assembled and sent message to device.", operationId);
            return Result<OperationAssembledModel>.Success(assemblingResult.Data);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[OperationId: {OperationId}] Failed to assemble and send message.", operationId);
            return Result<OperationAssembledModel>.Failure(FailedToPublishMessage);
        }
    }
}
