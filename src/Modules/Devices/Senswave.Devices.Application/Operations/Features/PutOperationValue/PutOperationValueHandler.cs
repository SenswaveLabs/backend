using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.Operations.ValueObjects;
using Senswave.Integration.DataTransfer.MessageOperationProcessed;
using Senswave.Integration.DataTransfer.PublishMessage;

namespace Senswave.Devices.Application.Operations.Features.PutOperationValue;

public class PutOperationValueHandler(
    IOperationQueryRepository repository,
    IOperationCommandRepository commandRepository,
    IOperationMessageAssembler interpreter,
    IRequestClient<PublishMessageToDeviceRequest> requestClient,
    IPublishMessageBus bus,
    ILogger<PutOperationValueHandler> logger)
    : ICommandHandler<PutOperationValueCommand>
{
    public async Task<IResult> Handle(PutOperationValueCommand request, CancellationToken cancellationToken)
    {
        var operation = await repository.GetOperationWithDevice(request.UserId, request.OperationId, cancellationToken);

        if (operation is null)
        {
            return Result.Failure([PutOperationValueErrors.OperationNotFound]);
        }

        var preparingResult = interpreter.AssembleMessage(operation, request.Value);

        if (preparingResult.IsFailure)
        {
            logger.LogError("Failed to prepare message for operation {operationId}", operation.Id);

            return Result.Failure([PutOperationValueErrors.OperationValueProcessingError]);
        }

        var newOperationValue = new OperationValue
        {
            ProcessedAtUtc = DateTime.UtcNow,
            Value = request.Value,
        };

        operation.OperationValues.Add(newOperationValue);

        var operationProcessed = new PublishMessageToDeviceRequest()
        {
            DataSourceReferenceId = operation.DataSourceReferenceId,
            Payload = preparingResult.Data.ToString()!,
        };
        // Send message to device
        var published = await requestClient.GetResponse<PublishMessageToDeviceResponse>(operationProcessed, cancellationToken);

        if (published.Message.IsFailure)
            return Result.Failure([PutOperationValueErrors.FailedToPublishMessage, published.Message.Error]);
        
        // Update other users values
        await bus.Publish(new MessageOperationProcessedEvent
        {
            OperationId = operation.Id,
            HomeId = operation.Device.HomeReferenceId,
            OperationType = nameof(operation.OperationType),
            OperationValue = request.Value
        }, cancellationToken);

        // Store new operation value
        await commandRepository.UpdateAndSaveOperation(operation, cancellationToken);

        return Result.Success();
    }
}
