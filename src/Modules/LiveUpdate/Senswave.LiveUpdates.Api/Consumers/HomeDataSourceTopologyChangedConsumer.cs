using Senswave.Integration.Homes.Events;
using Senswave.LiveUpdates.Api.Services.HomesUpdates;
using Senswave.LiveUpdates.Api.Services.Subscriptions;

namespace Senswave.LiveUpdates.Api.Consumers;

internal sealed class HomeDataSourceTopologyChangedConsumer(
    IActiveLiveUpdatesSubscriptionService subscriptions,
    IHomesUpdateService homesUpdates) : IConsumer<HomeDataSourceTopologyChangedEvent>
{
    public async Task Consume(ConsumeContext<HomeDataSourceTopologyChangedEvent> context)
    {
        await subscriptions.ApplyDataSourceTopologyChange(
            context.Message.HomeId,
            context.Message.PreviousDataSourceId,
            context.Message.CurrentDataSourceId,
            context.CancellationToken);
        await homesUpdates.UpdateHomeDataSource(context.Message, context.CancellationToken);
    }
}
