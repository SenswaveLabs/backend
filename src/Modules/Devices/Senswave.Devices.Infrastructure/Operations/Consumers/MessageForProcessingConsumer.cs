using MassTransit;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.Widgets.Services;
using Senswave.Integration.DataTransfer.MessageReceivedFromDevice;

namespace Senswave.Devices.Infrastructure.Operations.Consumers;

public class MessageForProcessingConsumer(
    IOperationProcessingService operationService,
    IWidgetActionService widgetService,
    IDeviceActionService deviceService) : IConsumer<MessageReceivedFromDeviceEvent>
{
    public async Task Consume(ConsumeContext<MessageReceivedFromDeviceEvent> context)
    {
        var resuly = await operationService.ProcessOperationsWithEvent(
            context.Message.SubscribtionId,
            context.Message.Payload,
            context.CancellationToken);
        
        await deviceService.DeviceTileActionEvent(resuly.Data, context.CancellationToken);
        await widgetService.WidgetActionEvent(resuly.Data, context.CancellationToken);
    }
}
