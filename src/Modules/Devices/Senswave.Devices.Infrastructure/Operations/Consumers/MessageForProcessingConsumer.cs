using MassTransit;
using Senswave.Abstractions.Messaging;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.Operations.ValueObjects;
using Senswave.Integration.Messaging.FromDevice;
using Senswave.Integration.Messaging.ToUser;

namespace Senswave.Devices.Application.Operations.Consumers;

public class MessageForProcessingConsumer(IConsumersOperationRepository repository, 
    IMessageProcessor processor,
    IMessageBus messageBus) : IConsumer<MessageReceivedFromDeviceEvent>
{
    public async Task Consume(ConsumeContext<MessageReceivedFromDeviceEvent> context)
    {
        //TODO: Inbox

        var operations = await repository.GetOperationsBySubscribtionWithDevice(context.Message.SubscribtionId, context.CancellationToken);

        var processedOperations = new List<MessageProcessedByOperationEvent>();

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

                processedOperations.Add(new MessageProcessedByOperationEvent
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
    }
}
