using Microsoft.AspNetCore.SignalR;
using Senswave.LiveUpdates.Api.Extensions;
using Senswave.LiveUpdates.Api.Hubs;
using System.Text.Json.Nodes;

namespace Senswave.LiveUpdates.Api.Services.DevicesUpdates;

public sealed class DevicesUpdateService(
    IHubContext<LiveUpdatesHub, ILiveUpdatesHub> context,
    ILogger<DevicesUpdateService> logger) : IDevicesUpdateService
{
    public Task UpdateDeviceTile(Guid deviceId)
    {
        using (var activity = LiveUpdatesModule.ModuleActivity.StartActivity("SignalR Update client"))
        {

            var groupName = deviceId.ToDevicesGroupName();

            var message = new JsonObject()
            {
                ["deviceId"] = deviceId
            };

            activity.AddEvent(new("End Internal Processing"));

            return context.Clients
                .Group(groupName)
                .Update("deviceTileActionUpdate", message);
        }
    }

    public Task UpdateWidgets(Guid deviceId, List<Guid> widgets)
    {
        using (var activity = LiveUpdatesModule.ModuleActivity.StartActivity("SignalR Update client"))
        {
            if (widgets.Count == 0)
            {
                logger.LogWarning("[Device: {deviceId}] No widgets to update.", deviceId);
                return Task.CompletedTask;
            }

            var groupName = deviceId.ToDevicesGroupName();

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

            logger.LogInformation("[Device: {deviceId}] Device update for widgets: {widgetCount} widgets.", deviceId, widgets.Count);

            activity.AddEvent(new("End Internal Processing"));

            return context.Clients
                .Group(groupName)
                .Update("widgetsActionUpdate", message);
        }
    }
}
