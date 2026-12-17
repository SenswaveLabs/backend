using Microsoft.EntityFrameworkCore;
using Senswave.Integration.Automations.Remove;
using Senswave.Integration.Shared;

namespace Senswave.Automations.Infrastructure.Consumers;

/// <summary>
/// Deletes every automation of a home before the home itself is deleted. Running it again deletes nothing more,
/// so the home delete can be retried. No review is sent, because the automations are gone with the home.
/// </summary>
internal sealed class HomeAutomationsRemoveConsumer(
    AutomationsContext automationsContext,
    ILogger<HomeAutomationsRemoveConsumer> logger) : IConsumer<HomeAutomationsRemoveRequest>
{
    public async Task Consume(ConsumeContext<HomeAutomationsRemoveRequest> context)
    {
        try
        {
            var homeReferences = await automationsContext.HomeReferences
                .Where(x => x.HomeId == context.Message.HomeId)
                .ToListAsync(context.CancellationToken);

            // The database deletes conditions and results with their automation.
            var automations = await automationsContext.Automations
                .Where(x => x.HomesReference.HomeId == context.Message.HomeId)
                .ToListAsync(context.CancellationToken);

            automationsContext.Automations.RemoveRange(automations);
            automationsContext.HomeReferences.RemoveRange(homeReferences);
            await automationsContext.SaveChangesAsync(context.CancellationToken);

            logger.LogInformation("[Home: {homeId}] Deleted {count} automations of the home.",
                context.Message.HomeId,
                automations.Count);

            await context.RespondAsync(new HomeAutomationsRemoveResponse());
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Home: {homeId}] Failed to delete automations of the home.", context.Message.HomeId);

            await context.RespondAsync(new HomeAutomationsRemoveResponse
            {
                StatusCode = InternalRequestStatus.Failure,
                Error = Error.ServerError("HomeAutomationsRemoveFailed", "Failed to delete automations of the home. Please try again.")
            });
        }
    }
}
