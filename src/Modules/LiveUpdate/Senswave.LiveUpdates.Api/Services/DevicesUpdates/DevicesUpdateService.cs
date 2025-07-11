using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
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
        var groupName = deviceId.ToDevicesGroupName();

        var message = new JsonObject()
        {
            ["deviceId"] = deviceId
        };

        return context.Clients
            .Group(groupName)
            .Update("deviceTileActionUpdate", message);
    }

    public Task UpdateWidgets(Guid deviceId, List<Guid> widgets)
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

        return context.Clients
            .Group(groupName)
            .Update("widgetsActionUpdate", message);
    }
}
