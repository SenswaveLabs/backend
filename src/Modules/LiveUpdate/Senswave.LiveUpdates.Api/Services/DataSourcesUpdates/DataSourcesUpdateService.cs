using Microsoft.AspNetCore.SignalR;
using Senswave.Integration.DataSource.Events;
using Senswave.Integration.DataTransfer.DataSourceState;
using Senswave.LiveUpdates.Api.Diagnostics;
using Senswave.LiveUpdates.Api.Events;
using Senswave.LiveUpdates.Api.Events.DataSources;
using Senswave.LiveUpdates.Api.Extensions;
using Senswave.LiveUpdates.Api.Hubs;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.LiveUpdates.Api.Services.DataSourcesUpdates;

internal sealed class DataSourcesUpdateService(
    ILiveUpdatesActivityProvider activityProvider,
    LiveUpdatesMetrics metrics,
    IHubContext<LiveUpdatesHub, ILiveUpdatesHub> context,
    ILogger<DataSourcesUpdateService> logger) : IDataSourcesUpdateService
{
    public Task UpdateDataSource(DataSourceChangedEvent update, CancellationToken cancellationToken)
    {
        var (updateType, payload) = update.Resource switch
        {
            DataSourceChangeResource.Topology => (
                DataSourcesLiveEventNames.DataSourcesTopologyUpdate,
                Serialize(new DataSourcesTopologyUpdatedLiveEvent(
                    update.EventId,
                    update.DataSourceId,
                    update.Change.ToString(),
                    update.OccurredAtUtc))),
            DataSourceChangeResource.Metadata => (
                DataSourcesLiveEventNames.DataSourceMetadataUpdate,
                Serialize(new DataSourceMetadataUpdatedLiveEvent(
                    update.EventId,
                    update.DataSourceId,
                    update.OccurredAtUtc))),
            DataSourceChangeResource.Subscriptions => (
                DataSourcesLiveEventNames.DataSourceSubscriptionsUpdate,
                Serialize(new DataSourceSubscriptionsUpdatedLiveEvent(
                    update.EventId,
                    update.DataSourceId,
                    update.SubscriptionId,
                    update.Change.ToString(),
                    update.OccurredAtUtc))),
            _ => throw new ArgumentOutOfRangeException(nameof(update), update.Resource, "Unknown Data Source change resource."),
        };

        return Send(update.DataSourceId, update.OwnerId, update.EventId, updateType, payload);
    }

    public Task UpdateDataSourceState(DataSourceStateEvent update, CancellationToken cancellationToken)
    {
        var payload = Serialize(new DataSourceStateUpdatedLiveEvent(
            update.EventId,
            update.DataSourceId,
            update.State,
            update.OccurredAtUtc));

        return Send(
            update.DataSourceId,
            update.OwnerId,
            update.EventId,
            DataSourcesLiveEventNames.DataSourceStateUpdate,
            payload);
    }

    public Task UpdateDataSourceSessions(DataSourceSessionChangedEvent update, CancellationToken cancellationToken)
    {
        var payload = Serialize(new DataSourceSessionsUpdatedLiveEvent(
            update.EventId,
            update.DataSourceId,
            update.SessionId,
            update.Change.ToString(),
            update.OccurredAtUtc));

        return Send(
            update.DataSourceId,
            update.OwnerId,
            update.EventId,
            DataSourcesLiveEventNames.DataSourceSessionsUpdate,
            payload);
    }

    private async Task Send(Guid dataSourceId, Guid ownerId, Guid eventId, string updateType, JsonNode payload)
    {
        using var activity = activityProvider.StartActivity("SignalR Data Source update");

        var groupName = dataSourceId.ToDataSourcesGroupName();
        var groups = ownerId == Guid.Empty
            ? new[] { groupName }
            : [groupName, ownerId.ToUsersGroupName()];

        activity?.AddTag("signalr.groups", string.Join(',', groups));
        activity?.AddTag("signalr.request.type", updateType);
        activity?.AddTag("signalr.request.datasource_id", dataSourceId);
        activity?.AddTag("signalr.request.event_id", eventId);

        logger.LogInformation("[DataSourceId: {DataSourceId}] [EventId: {EventId}] [UpdateType: {UpdateType}] [GroupCount: {GroupCount}] Sending update to SignalR groups.",
            dataSourceId,
            eventId,
            updateType,
            groups.Length);

        try
        {
            await context.Clients
                .Groups(groups)
                .Update(updateType, payload);
            metrics.RecordDataSourceUpdateSent(updateType, groups.Length);
        }
        catch
        {
            metrics.RecordDataSourceUpdateFailure(updateType);
            throw;
        }
    }

    private static JsonNode Serialize<T>(T payload) where T : class =>
        JsonSerializer.SerializeToNode(payload, LiveEventSerialization.Options)!;
}
