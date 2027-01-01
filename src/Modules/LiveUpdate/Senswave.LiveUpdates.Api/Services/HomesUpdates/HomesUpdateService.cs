using Microsoft.AspNetCore.SignalR;
using Senswave.Integration.Automations.Events;
using Senswave.Integration.Homes.Events;
using Senswave.LiveUpdates.Api.Diagnostics;
using Senswave.LiveUpdates.Api.Events;
using Senswave.LiveUpdates.Api.Events.Automations;
using Senswave.LiveUpdates.Api.Events.Homes;
using Senswave.LiveUpdates.Api.Extensions;
using Senswave.LiveUpdates.Api.Hubs;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.LiveUpdates.Api.Services.HomesUpdates;

internal sealed class HomesUpdateService(
    ILiveUpdatesActivityProvider activityProvider,
    LiveUpdatesMetrics metrics,
    IHubContext<LiveUpdatesHub, ILiveUpdatesHub> context,
    ILogger<HomesUpdateService> logger) : IHomesUpdateService
{
    public Task UpdateHome(HomeChangedEvent update, CancellationToken cancellationToken)
    {
        var (updateType, payload) = update.Resource switch
        {
            HomeChangeResource.Topology => (HomesLiveEventNames.HomesTopologyUpdate, Serialize(
                new HomesTopologyUpdatedLiveEvent(update.EventId, update.HomeId, update.Change.ToString(), update.OccurredAtUtc))),
            HomeChangeResource.Metadata => (HomesLiveEventNames.HomeMetadataUpdate, Serialize(
                new HomeMetadataUpdatedLiveEvent(update.EventId, update.HomeId, update.OccurredAtUtc))),
            HomeChangeResource.Rooms => (HomesLiveEventNames.HomeRoomsUpdate, Serialize(
                new HomeRoomsUpdatedLiveEvent(update.EventId, update.HomeId, RequiredResourceId(update), update.Change.ToString(), update.OccurredAtUtc))),
            HomeChangeResource.Sharings => (HomesLiveEventNames.HomeSharingsUpdate, Serialize(
                new HomeSharingsUpdatedLiveEvent(update.EventId, update.HomeId, RequiredResourceId(update), update.Change.ToString(), update.OccurredAtUtc))),
            HomeChangeResource.SharingInvitations => (HomesLiveEventNames.HomeSharingInvitationsUpdate, Serialize(
                new HomeSharingInvitationsUpdatedLiveEvent(update.EventId, update.HomeId, RequiredResourceId(update), update.Change.ToString(), update.OccurredAtUtc))),
            _ => throw new ArgumentOutOfRangeException(nameof(update), update.Resource, "Unknown Home change resource."),
        };

        var groups = update.Resource is HomeChangeResource.Metadata or HomeChangeResource.Rooms
            ? [update.HomeId.ToHomesGroupName()]
            : update.TargetUserIds.Where(id => id != Guid.Empty).Distinct().Select(id => id.ToUsersGroupName()).ToArray();

        return Send(update.HomeId, update.EventId, updateType, payload, groups);
    }

    public Task UpdateHomeDataSource(HomeDataSourceTopologyChangedEvent update, CancellationToken cancellationToken)
    {
        var payload = Serialize(new HomeDataSourceUpdatedLiveEvent(
            update.EventId,
            update.HomeId,
            update.CurrentDataSourceId ?? update.PreviousDataSourceId,
            update.Change.ToString(),
            update.OccurredAtUtc));

        return Send(update.HomeId, update.EventId, HomesLiveEventNames.HomeDataSourceUpdate, payload,
            [update.HomeId.ToHomesGroupName()]);
    }

    public Task UpdateAutomationReview(AutomationReviewRequiredEvent update, CancellationToken cancellationToken)
    {
        var payload = Serialize(new AutomationRequiresReviewLiveEvent(
            update.EventId, update.HomeId, update.AutomationId, update.OccurredAtUtc));

        return Send(update.HomeId, update.EventId, AutomationsLiveEventNames.AutomationRequiresReview, payload,
            [update.HomeId.ToHomesGroupName()]);
    }

    private async Task Send(Guid homeId, Guid eventId, string updateType, JsonNode payload, string[] groups)
    {
        if (groups.Length == 0)
        {
            logger.LogWarning("[HomeId: {HomeId}] [EventId: {EventId}] [UpdateType: {UpdateType}] No SignalR recipients for the update.", homeId, eventId, updateType);
            return;
        }

        using var activity = activityProvider.StartActivity("SignalR Home update");
        activity?.AddTag("signalr.groups", string.Join(',', groups));
        activity?.AddTag("signalr.request.type", updateType);
        activity?.AddTag("signalr.request.home_id", homeId);
        activity?.AddTag("signalr.request.event_id", eventId);

        try
        {
            await context.Clients.Groups(groups).Update(updateType, payload);
            metrics.RecordHomeUpdateSent(updateType, groups.Length);
        }
        catch
        {
            metrics.RecordHomeUpdateFailure(updateType);
            throw;
        }
    }

    private static Guid RequiredResourceId(HomeChangedEvent update) => update.ResourceId
        ?? throw new InvalidOperationException($"{update.Resource} update requires a resource identifier.");

    private static JsonNode Serialize<T>(T payload) where T : class =>
        JsonSerializer.SerializeToNode(payload, LiveEventSerialization.Options)!;
}
