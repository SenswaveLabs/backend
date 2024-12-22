using MassTransit;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Application.Operations.Extensions;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Operations.Options;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.Operations.ValueObjects;
using Senswave.Integration.DataTransfer.MessageOperationProcessed;
using Senswave.Integration.DataTransfer.PublishMessageToDevice;

namespace Senswave.Devices.Application.Operations.Services;

public class OperationService(
    IPublishMessageBus bus,
    IOperationCommandRepository repository,
    IOperationQueryRepository queryRepository,
    IOperationCleanupRepository cleanupRepository,
    IOperationMessageAssembler assembler,
    IOperationMessageProcessor processor,
    IOptions<OperationOptions> options,
    IRequestClient<PublishMessageToDeviceRequest> requestClient,
    ILogger<OperationService> logger) : IOperationService
{
    #region Error

    private readonly static Error AssemblingError = Error.Failure("FailedToAssembleMessage");
    private readonly static Error FailedToFindOperation = Error.Failure("FailedToFindOperation");
    private readonly static Error FailedToPublishMessage = Error.Failure("FailedToPublishMessage");
    private readonly static Error FailedToProcessMessage = Error.Failure("FailedToProcessMessage");

    #endregion

    private readonly int _maxOperationValues = options?.Value?.OperationValue?.MaximalNumberOfValues ?? 100;

    public async Task<Result<List<Guid>>> ProcessOperationWithProcessedEvent(Guid dataSourceSubscribtionReferenceId, string payload, CancellationToken cancellationToken)
    {
        var operations = await repository.GetOperationsByReference(dataSourceSubscribtionReferenceId, cancellationToken);

        var processedOperations = new List<MessageOperationProcessedEvent>();

        foreach (var operation in operations)
        {
            var result = processor.ProcessMessage(operation, payload);

            if (result.IsSuccess)
            {
                var operationValue = new OperationValue
                {
                    Operation = operation,
                    ProcessedAtUtc = DateTime.UtcNow,
                    Value = result.Data
                };

                operation.OperationValues.Add(operationValue);

                processedOperations.Add(new MessageOperationProcessedEvent
                {
                    HomeId = operation.Device.HomeReferenceId,
                    OperationId = operation.Id,
                    OperationType = nameof(operation.OperationType),
                    Value = result.Data
                });
            }
        }

        var updateSaved = await repository.UpdateOperationsWithValue(operations, cancellationToken);

        if (!updateSaved) 
        {
            logger.LogError("[DataSourceReferenceId {dataSourceReferenceId}] Failed to process message.", dataSourceSubscribtionReferenceId);
            return Result<List<Guid>>.Failure(FailedToProcessMessage);
        }

        foreach (var value in processedOperations)
        {
            await bus.Publish(value, cancellationToken);
        }

        var operationIds = operations
            .Select(x => x.Id)
            .ToList();

        await cleanupRepository
            .RemoveOperationValues(operationIds, _maxOperationValues, cancellationToken);

        return Result<List<Guid>>.Success(operationIds);
    }

    public async Task<Result<OperationAssembledModel>> AssembleMessageAndSendToDevice(Guid operationId, string value, CancellationToken cancellationToken)
    {
        try
        {
            var operation = await repository.GetOperation(operationId, cancellationToken);

            if (operation is null)
            {
                logger.LogWarning("[Operation: {operationId}] Failed to load operation.", operationId);
                return Result<OperationAssembledModel>.Failure(FailedToFindOperation);
            }

            // Value is validated here
            var assemblingResult = assembler.AssembleMessage(operation, value);

            if (!assemblingResult)
            {
                logger.LogError("[Operation: {operationId}] Failed to assemble message.", operationId);
                return Result<OperationAssembledModel>.Failure(AssemblingError);
            }

            var publishMessageEvent = new PublishMessageToDeviceRequest()
            {
                DataSourceReferenceId = operation.DataReference.DataSourceDataReferenceId,
                Payload = assemblingResult.Data.Payload.ToString()!,
            };

            var published = await requestClient.GetResponse<PublishMessageToDeviceResponse>(publishMessageEvent, cancellationToken);

            if (published.Message.IsFailure)
                return Result<OperationAssembledModel>.Failure([FailedToPublishMessage, published.Message.Error]);

            await repository.UpdateOperationWithValue(operation, value, cancellationToken);

            await cleanupRepository
                .RemoveOperationValues(operation.Id, _maxOperationValues, cancellationToken);

            return Result<OperationAssembledModel>.Success(assemblingResult.Data);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Operation: {operationId}] Failed to assemble and send message.", operationId);
            return Result<OperationAssembledModel>.Failure(FailedToPublishMessage);
        }
    }

    public async Task<Result<OperationAssembledModel>> AssembleMessageAndSendToDeviceWithProcessedEvent(Guid operationId, string value,  CancellationToken cancellationToken)
    {
        var sendingResult = await AssembleMessageAndSendToDevice(operationId, value, cancellationToken);

        if (!sendingResult)
            return sendingResult;
   
        try
        {
            var operation = await queryRepository.GetOperation(operationId, cancellationToken);

            if (operation is null)
            {
                logger.LogError("[Operation: {operationId}] Failed to send updates however operation was send to device.");
                return Result<OperationAssembledModel>.Success(sendingResult.Data);
            }

            var processedEvent = new MessageOperationProcessedEvent
            {
                OperationId = operationId,
                HomeId = operation.Device.HomeReferenceId,
                OperationType = operation.OperationType.FromOperationType(),
                Value = value
            };

            await bus.Publish(processedEvent, cancellationToken);

            return Result<OperationAssembledModel>.Success(sendingResult.Data);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Operation: {operationId}] Failed to send updates however operation was send to device.");
            return Result<OperationAssembledModel>.Success(sendingResult.Data);
        }
    }
}
