using Microsoft.AspNetCore.SignalR;
using Senswave.Integration.Automations.Events;
using Senswave.LiveUpdates.Api.Diagnostics;
using Senswave.LiveUpdates.Api.Events;
using Senswave.LiveUpdates.Api.Events.Automations;
using Senswave.LiveUpdates.Api.Extensions;
using Senswave.LiveUpdates.Api.Hubs;
using System.Text.Json;

namespace Senswave.LiveUpdates.Api.Services.AutomationsUpdates;

internal sealed class AutomationsUpdateService(
    ILiveUpdatesActivityProvider activityProvider,
    LiveUpdatesMetrics metrics,
    IHubContext<LiveUpdatesHub, ILiveUpdatesHub> context,
    ILogger<AutomationsUpdateService> logger) : IAutomationsUpdateService
{
    public async Task UpdateAutomationRequiresReview(AutomationRequiresReviewEvent update, CancellationToken cancellationToken)
    {
        const string updateType = AutomationsLiveEventNames.AutomationRequiresReview;

        if (update.OwnerId == Guid.Empty)
        {
            logger.LogWarning("[Automation: {automationId}][Event: {eventId}] No SignalR recipients for {updateType}.",
                update.AutomationId, update.EventId, updateType);
            return;
        }

        var group = update.OwnerId.ToUsersGroupName();
        var payload = JsonSerializer.SerializeToNode(new AutomationRequiresReviewLiveEvent(
            update.EventId,
            update.HomeId,
            update.AutomationId,
            update.ReviewType,
            update.OccurredAtUtc), LiveEventSerialization.Options)!;

        using var activity = activityProvider.StartActivity("SignalR Automation update");
        activity?.AddTag("signalr.group", group);
        activity?.AddTag("signalr.request.type", updateType);
        activity?.AddTag("signalr.request.home_id", update.HomeId);
        activity?.AddTag("signalr.request.automation_id", update.AutomationId);
        activity?.AddTag("signalr.request.event_id", update.EventId);

        try
        {
            await context.Clients.Group(group).Update(updateType, payload);
            metrics.RecordAutomationUpdateSent(updateType);
        }
        catch
        {
            metrics.RecordAutomationUpdateFailure(updateType);
            throw;
        }
    }
}
