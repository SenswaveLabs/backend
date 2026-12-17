using Senswave.Integration.Automations.Events;
using Senswave.LiveUpdates.Api.Services.AutomationsUpdates;

namespace Senswave.LiveUpdates.Api.Consumers;

internal sealed class AutomationRequiresReviewConsumer(
    IAutomationsUpdateService service,
    ILogger<AutomationRequiresReviewConsumer> logger) : IConsumer<AutomationRequiresReviewEvent>
{
    public async Task Consume(ConsumeContext<AutomationRequiresReviewEvent> context)
    {
        await service.UpdateAutomationRequiresReview(context.Message, context.CancellationToken);
        logger.LogInformation("[Automation: {automationId}][Event: {eventId}] Sent {reviewType} review update.",
            context.Message.AutomationId, context.Message.EventId, context.Message.ReviewType);
    }
}
