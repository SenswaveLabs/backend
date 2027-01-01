using Senswave.Integration.Automations.Events;
using Senswave.LiveUpdates.Api.Services.HomesUpdates;

namespace Senswave.LiveUpdates.Api.Consumers;

internal sealed class AutomationReviewRequiredConsumer(
    IHomesUpdateService service,
    ILogger<AutomationReviewRequiredConsumer> logger) : IConsumer<AutomationReviewRequiredEvent>
{
    public async Task Consume(ConsumeContext<AutomationReviewRequiredEvent> context)
    {
        await service.UpdateAutomationReview(context.Message, context.CancellationToken);

        logger.LogInformation("[HomeId: {HomeId}] [AutomationId: {AutomationId}] [EventId: {EventId}] Automation review update sent.",
            context.Message.HomeId, context.Message.AutomationId, context.Message.EventId);
    }
}
