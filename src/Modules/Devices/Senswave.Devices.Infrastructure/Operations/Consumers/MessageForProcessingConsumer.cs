using MassTransit;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.Widgets.Services;
using Senswave.Integration.DataTransfer.MessageReceivedFromDevice;

namespace Senswave.Devices.Infrastructure.Operations.Consumers;

public class MessageForProcessingConsumer(
    IOperationService operationService,
    IWidgetService widgetService,
    IDeviceService deviceService) : IConsumer<MessageReceivedFromDeviceEvent>
{
    public async Task Consume(ConsumeContext<MessageReceivedFromDeviceEvent> context)
    {
        var resuly = await operationService.ProcessOperationWithProcessedEvent(
            context.Message.SubscribtionId,
            context.Message.Payload,
            context.CancellationToken);
        
        await deviceService.OperationAction(resuly.Data, context.CancellationToken);
        await widgetService.OperationAction(resuly.Data, context.CancellationToken);
    }
}
