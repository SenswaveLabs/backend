using Senswave.Integration.Devices.Events;
using Senswave.LiveUpdates.Api.Services.DevicesUpdates;
using Senswave.LiveUpdates.Api.Services.Subscriptions;

namespace Senswave.LiveUpdates.Api.Consumers;

internal sealed class DeviceTopologyChangedConsumer(
    IActiveLiveUpdatesSubscriptionService subscriptions,
    IDevicesUpdateService service,
    ILogger<DeviceTopologyChangedConsumer> logger) : IConsumer<DeviceTopologyChangedEvent>
{
    public async Task Consume(ConsumeContext<DeviceTopologyChangedEvent> context)
    {
        var connectionIds = await subscriptions.ApplyDeviceTopologyChange(
            context.Message.HomeId,
            context.Message.DeviceId,
            context.Message.IsDeleted,
            context.CancellationToken);

        await service.UpdateTopology(context.Message, connectionIds, context.CancellationToken);

        logger.LogInformation("[HomeId: {HomeId}] [DeviceId: {DeviceId}] Live update topology updated.",
            context.Message.HomeId, context.Message.DeviceId);
    }
}
