using MassTransit;
using Microsoft.Extensions.Options;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Operations.Options;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.Operations.ValueObjects;
using Senswave.Integration.DataTransfer.MessageOperationProcessed;
using Senswave.Integration.DataTransfer.MessageReceivedFromDevice;

namespace Senswave.Devices.Infrastructure.Operations.Consumers;

public class MessageForProcessingConsumer(IConsumersOperationRepository repository,
    IOperationMessageProcessor processor,
    IOperationValueCleanupRepository cleanupRepository,
    IOptions<OperationOptions> options,
    IPublishMessageBus messageBus) : IConsumer<MessageReceivedFromDeviceEvent>
{
    private readonly OperationOptions _operationOptions = options.Value;

    public async Task Consume(ConsumeContext<MessageReceivedFromDeviceEvent> context)
    {
        var operations = await repository.GetOperationsBySubscribtionWithDevice(context.Message.SubscribtionId, context.CancellationToken);

        var processedOperations = new List<MessageOperationProcessedEvent>();

        foreach (var operation in operations)
        {
            var result = processor.ProcessMessage(operation, context.Message.Payload);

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
                    OperationValue = result.Data
                });
            }
        }

        await repository.SaveUpdatesOnOperations(operations, context.CancellationToken);

        foreach (var value in processedOperations)
        {
            await messageBus.Publish(value, context.CancellationToken);
        }

        await cleanupRepository.RemoveOperationValues(operations.Select(x => x.Id).ToList(),
            _operationOptions.OperationValue.MaximalNumberOfValues,
            context.CancellationToken);
    }
}
