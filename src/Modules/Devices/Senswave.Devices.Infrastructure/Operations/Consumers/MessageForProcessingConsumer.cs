using MassTransit;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.Operations.ValueObjects;
using Senswave.Integration.DataSource.Events;

namespace Senswave.Devices.Application.Operations.Consumers;

public class MessageForProcessingConsumer(IConsumersOperationRepository repository, IMessageProcessor processor) : IConsumer<MessageForProcessing>
{
    public async Task Consume(ConsumeContext<MessageForProcessing> context)
    {
        var operations = await repository.GetOperationsForSubscribtion(context.Message.SubscribtionId, context.CancellationToken);
        //TODO: Inbox ?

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
            }
        }

        await repository.SaveUpdatesOnOperations(operations, context.CancellationToken);
    }
}
