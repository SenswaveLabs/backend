using MassTransit;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Integration.DataTransfer.MessageReceivedFromDevice;

namespace Senswave.Devices.Infrastructure.Operations.Consumers;

public class MessageForProcessingConsumer(IOperationService operationService) : IConsumer<MessageReceivedFromDeviceEvent>
{
    public async Task Consume(ConsumeContext<MessageReceivedFromDeviceEvent> context)
    {
        await operationService.ProcessOperationWithProcessedEvent(
            context.Message.SubscribtionId,
            context.Message.Payload,
            context.CancellationToken);

        //TODO: Widgets updates, device tile updates
    }
}
