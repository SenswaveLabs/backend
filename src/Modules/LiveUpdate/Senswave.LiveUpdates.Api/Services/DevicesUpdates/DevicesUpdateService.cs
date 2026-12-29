using Microsoft.AspNetCore.SignalR;
using Senswave.Integration.Devices.Events;
using Senswave.LiveUpdates.Api.Diagnostics;
using Senswave.LiveUpdates.Api.Events;
using Senswave.LiveUpdates.Api.Events.Devices;
using Senswave.LiveUpdates.Api.Extensions;
using Senswave.LiveUpdates.Api.Hubs;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.LiveUpdates.Api.Services.DevicesUpdates;

public sealed class DevicesUpdateService(
    ILiveUpdatesActivityProvider activityProvider,
    LiveUpdatesMetrics metrics,
    IHubContext<LiveUpdatesHub, ILiveUpdatesHub> context,
    ILogger<DevicesUpdateService> logger) : IDevicesUpdateService
{
    private const string WidgetsUpdateType = DevicesLiveEventNames.WidgetsActionUpdate;

    private const string DeviceTileUpdateType = "deviceTileActionUpdate";

    private const string DevicePresenceUpdateType = "devicePresenceUpdate";
    private const string DeviceMetadataUpdateType = DevicesLiveEventNames.DeviceMetadataUpdate;
    private const string DeviceOperationsConfigurationUpdateType = DevicesLiveEventNames.DeviceOperationsConfigurationUpdate;
    private const string DeviceWidgetsConfigurationUpdateType = DevicesLiveEventNames.DeviceWidgetsConfigurationUpdate;
    private const string DeviceDashboardsConfigurationUpdateType = DevicesLiveEventNames.DeviceDashboardsConfigurationUpdate;
    private const string DevicePermissionsUpdateType = DevicesLiveEventNames.DevicePermissionsUpdate;

    public Task UpdateDeviceTile(Guid deviceId)
    {
        using var activity = activityProvider.StartActivity("SignalR /update");

        var groupName = deviceId.ToDevicesGroupName();

        activity?.AddTag("signalr.group", groupName);
        activity?.AddTag("signalr.request.type", DeviceTileUpdateType);
        activity?.AddTag("signalr.request.device_id", deviceId);

        var message = new JsonObject()
        {
            ["deviceId"] = deviceId
        };

        return context.Clients
            .Group(groupName)
            .Update(DeviceTileUpdateType, message);
    }

    public Task UpdateWidgets(Guid deviceId, List<Guid> widgets)
    {
        using var activity = activityProvider.StartActivity("SignalR /update");

        if (widgets.Count == 0)
        {
            logger.LogWarning("[DeviceId: {DeviceId}] No widgets to update.", deviceId);
            activity?.AddEvent(new("No widgets to update"));
            return Task.CompletedTask;
        }

        var groupName = deviceId.ToDevicesGroupName();

        activity?.AddTag("signalr.group", groupName);
        activity?.AddTag("signalr.request.type", WidgetsUpdateType);
        activity?.AddTag("signalr.request.device_id", deviceId);

        var items = new JsonArray();

        foreach (var widget in widgets)
        {
            items.Add(widget.ToString());
        }

        var message = new JsonObject
        {
            ["deviceId"] = deviceId,
            ["items"] = items
        };

        logger.LogInformation("[DeviceId: {DeviceId}] [WidgetCount: {WidgetCount}] Sending device update for widgets.", deviceId, widgets.Count);

        return context.Clients
            .Group(groupName)
            .Update(WidgetsUpdateType, message);
    }

    public Task UpdateDevicePresence(Guid deviceId)
    {
        using var activity = activityProvider.StartActivity("SignalR /update");

        var groupName = deviceId.ToDevicesGroupName();

        activity?.AddTag("signalr.group", groupName);
        activity?.AddTag("signalr.request.type", DevicePresenceUpdateType);
        activity?.AddTag("signalr.request.device_id", deviceId);

        var message = new JsonObject()
        {
            ["deviceId"] = deviceId
        };

        return context.Clients
            .Group(groupName)
            .Update(DevicePresenceUpdateType, message);
    }

    public Task UpdateTopology(DeviceTopologyChangedEvent update, IReadOnlyCollection<string> connectionIds, CancellationToken cancellationToken)
    {
        var payload = Serialize(new DevicesTopologyUpdatedLiveEvent(
            update.EventId,
            update.HomeId,
            update.DeviceId,
            update.Change.ToString(),
            update.OccurredAtUtc));

        return connectionIds.Count == 0
            ? NoRecipients(update.DeviceId, update.EventId, DevicesLiveEventNames.DevicesTopologyUpdate)
            : Send(
                update.DeviceId,
                update.EventId,
                DevicesLiveEventNames.DevicesTopologyUpdate,
                payload,
                context.Clients.Clients(connectionIds),
                connectionIds.Count,
                string.Join(',', connectionIds));
    }

    public Task UpdateConfiguration(DeviceConfigurationChangedEvent update, CancellationToken cancellationToken)
    {
        var (updateType, payload) = update.ChangeType switch
        {
            DeviceConfigurationChangeType.Metadata => (DeviceMetadataUpdateType, Serialize(
                new DeviceMetadataUpdatedLiveEvent(update.EventId, update.DeviceId, update.OccurredAtUtc))),
            DeviceConfigurationChangeType.Operations => (DeviceOperationsConfigurationUpdateType, Serialize(
                new DeviceOperationsConfigurationUpdatedLiveEvent(update.EventId, update.DeviceId, update.OperationId, update.Change.ToString(), update.OccurredAtUtc))),
            DeviceConfigurationChangeType.Widgets => (DeviceWidgetsConfigurationUpdateType, Serialize(
                new DeviceWidgetsConfigurationUpdatedLiveEvent(update.EventId, update.DeviceId, update.WidgetId, update.Change.ToString(), update.OccurredAtUtc))),
            DeviceConfigurationChangeType.Dashboards => (DeviceDashboardsConfigurationUpdateType, Serialize(
                new DeviceDashboardsConfigurationUpdatedLiveEvent(update.EventId, update.DeviceId, update.DashboardId, update.Change.ToString(), update.OccurredAtUtc))),
            _ => throw new ArgumentOutOfRangeException(nameof(update), update.ChangeType, "Unknown Device configuration resource."),
        };

        var group = update.DeviceId.ToDevicesGroupName();
        return Send(update.DeviceId, update.EventId, updateType, payload, context.Clients.Group(group), 1, group);
    }

    public Task UpdatePermissions(DevicePermissionsChangedEvent update, CancellationToken cancellationToken)
    {
        var groups = new[] { update.ActorUserId, update.UserId }
            .Where(id => id != Guid.Empty)
            .Distinct()
            .Select(id => id.ToUsersGroupName())
            .ToArray();

        if (groups.Length == 0)
            return NoRecipients(update.DeviceId, update.EventId, DevicePermissionsUpdateType);

        var payload = Serialize(new DevicePermissionsUpdatedLiveEvent(
            update.EventId,
            update.DeviceId,
            update.OccurredAtUtc));

        return Send(update.DeviceId, update.EventId, DevicePermissionsUpdateType, payload,
            context.Clients.Groups(groups), groups.Length, string.Join(',', groups));
    }

    private async Task Send(
        Guid deviceId,
        Guid eventId,
        string updateType,
        JsonNode payload,
        ILiveUpdatesHub recipients,
        int recipientCount,
        string recipientsDescription)
    {
        using var activity = activityProvider.StartActivity("SignalR Device update");
        activity?.AddTag("signalr.groups", recipientsDescription);
        activity?.AddTag("signalr.request.type", updateType);
        activity?.AddTag("signalr.request.device_id", deviceId);
        activity?.AddTag("signalr.request.event_id", eventId);

        logger.LogInformation("[DeviceId: {DeviceId}] [EventId: {EventId}] [UpdateType: {UpdateType}] [RecipientCount: {RecipientCount}] Sending update to SignalR recipients.",
            deviceId, eventId, updateType, recipientCount);

        try
        {
            await recipients.Update(updateType, payload);
            metrics.RecordDeviceUpdateSent(updateType, recipientCount);
        }
        catch
        {
            metrics.RecordDeviceUpdateFailure(updateType);
            throw;
        }
    }

    private Task NoRecipients(Guid deviceId, Guid eventId, string updateType)
    {
        logger.LogWarning("[DeviceId: {DeviceId}] [EventId: {EventId}] [UpdateType: {UpdateType}] No SignalR recipients for the update.", deviceId, eventId, updateType);
        return Task.CompletedTask;
    }

    private static JsonNode Serialize<T>(T payload) where T : class =>
        JsonSerializer.SerializeToNode(payload, LiveEventSerialization.Options)!;
}
