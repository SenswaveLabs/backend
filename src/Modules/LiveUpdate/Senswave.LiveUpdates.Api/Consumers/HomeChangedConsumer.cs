using Senswave.Integration.Homes.Events;
using Senswave.LiveUpdates.Api.Services.HomesUpdates;

namespace Senswave.LiveUpdates.Api.Consumers;

internal sealed class HomeChangedConsumer(
    IHomesUpdateService service,
    ILogger<HomeChangedConsumer> logger) : IConsumer<HomeChangedEvent>
{
    public async Task Consume(ConsumeContext<HomeChangedEvent> context)
    {
        await service.UpdateHome(context.Message, context.CancellationToken);
        logger.LogInformation("[HomeId: {HomeId}] [EventId: {EventId}] [Resource: {Resource}] [Change: {Change}] Home update sent.",
            context.Message.HomeId, context.Message.EventId, context.Message.Resource, context.Message.Change);
    }
}
