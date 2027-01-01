using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Infrastructure;
using Senswave.LiveUpdates.Api.Events.Devices;
using Senswave.TestInfrastructure.LiveUpdates;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.LiveUpdates.Devices;

/// <summary>
/// DeviceConfigurationChangedEvent: update and delete mutations reach clients
/// subscribed to the device's home (create mutations: DeviceUpdatesTests).
/// </summary>
[Collection(LiveUpdatesTestDefaults.Collection)]
[Trait("Collection", "EndTest")]
public class DeviceConfigurationLiveEventsTests(BaseTestEnvironment factory) : BaseLiveEventsTest(factory)
{
    [Fact]
    public async Task DeletingOperationEmitsOperationsConfigurationDeleted()
    {
        var homeId = await PostHomeWithBroker();
        var deviceId = await PostDevice(homeId);
        var operationId = await PostBooleanOperation(deviceId);
        var (client, _, updates) = await Connect(homeId: homeId);

        var response = await client.DeleteAsync($"{Paths.OperationsPath}/{operationId}");
        Assert.True(response.IsSuccessStatusCode);

        var payload = await updates.WaitFor(DevicesLiveEventNames.DeviceOperationsConfigurationUpdate,
            p => p.Has("operationId", operationId) && p.Has("change", "Deleted"));
        Assert.True(payload.Has("deviceId", deviceId));
        LiveUpdatesRecorder.AssertHasNoRoutingMetadata(payload);
    }

    [Fact]
    public async Task DeletingUsedSubscribtionEmitsOperationsConfigurationUpdated()
    {
        var brokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(brokerId, homeId);
        var deviceId = await PostDevice(homeId);
        var operationId = await PostBooleanOperation(deviceId);
        Guid subscriptionId;
        using (var scope = Factory.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
            subscriptionId = await context.Operations
                .Where(x => x.Id == operationId)
                .Select(x => x.DataPointId!.Value)
                .FirstAsync();
        }
        var (client, _, updates) = await Connect(homeId: homeId);

        var response = await client.DeleteAsync(Paths.SubscribtionPath(brokerId, subscriptionId));
        Assert.True(response.IsSuccessStatusCode);

        var payload = await updates.WaitFor(DevicesLiveEventNames.DeviceOperationsConfigurationUpdate,
            p => p.Has("operationId", operationId) && p.Has("change", "Updated"));
        Assert.True(payload.Has("deviceId", deviceId));
    }

    [Fact]
    public async Task DeletingWidgetEmitsWidgetsConfigurationDeleted()
    {
        var homeId = await PostHomeWithBroker();
        var deviceId = await PostDevice(homeId);
        var widgetId = await PostButtonWidget(await PostBooleanOperation(deviceId));
        var dashboardId = await PostDashboard(deviceId);
        await SetWidgetOnDashboard(dashboardId, widgetId);
        var (client, _, updates) = await Connect(homeId: homeId);

        var response = await client.DeleteAsync($"{Paths.WidgetsPath}/{widgetId}");
        Assert.True(response.IsSuccessStatusCode);

        var payload = await updates.WaitFor(DevicesLiveEventNames.DeviceWidgetsConfigurationUpdate,
            p => p.Has("widgetId", widgetId) && p.Has("change", "Deleted"));
        Assert.True(payload.Has("deviceId", deviceId));
        await updates.WaitFor(DevicesLiveEventNames.DeviceDashboardsConfigurationUpdate,
            p => p.Has("dashboardId", dashboardId) && p.Has("change", "Updated"));
    }

    [Fact]
    public async Task DeletingUsedOperationEmitsUpdatesOfEverythingThatChanged()
    {
        var homeId = await PostHomeWithBroker();
        var deviceId = await PostDevice(homeId);
        var operationId = await PostBooleanOperation(deviceId);
        var widgetId = await PostButtonWidget(operationId);
        var dashboardId = await PostDashboard(deviceId);
        await SetWidgetOnDashboard(dashboardId, widgetId);
        await PatchDeviceWithSwitchTile(deviceId, operationId);
        var (client, _, updates) = await Connect(homeId: homeId);

        var response = await client.DeleteAsync($"{Paths.OperationsPath}/{operationId}");
        Assert.True(response.IsSuccessStatusCode);

        await updates.WaitFor(DevicesLiveEventNames.DeviceOperationsConfigurationUpdate,
            p => p.Has("operationId", operationId) && p.Has("change", "Deleted"));
        await updates.WaitFor(DevicesLiveEventNames.DeviceWidgetsConfigurationUpdate,
            p => p.Has("widgetId", widgetId) && p.Has("change", "Deleted"));
        await updates.WaitFor(DevicesLiveEventNames.DeviceDashboardsConfigurationUpdate,
            p => p.Has("dashboardId", dashboardId) && p.Has("change", "Updated"));
        await updates.WaitFor(DevicesLiveEventNames.DeviceMetadataUpdate, p => p.Has("deviceId", deviceId));
    }

    [Fact]
    public async Task ChangingWidgetStateEmitsWidgetsConfigurationUpdated()
    {
        var homeId = await PostHomeWithBroker();
        var deviceId = await PostDevice(homeId);
        var widgetId = await PostButtonWidget(await PostBooleanOperation(deviceId));
        var (client, _, updates) = await Connect(homeId: homeId);

        var response = await client.PutAsync($"{Paths.WidgetsPath}/{widgetId}/state",
            new JsonObject { ["enabled"] = false }.Serialize());
        Assert.True(response.IsSuccessStatusCode);

        var payload = await updates.WaitFor(DevicesLiveEventNames.DeviceWidgetsConfigurationUpdate,
            p => p.Has("widgetId", widgetId) && p.Has("change", "Updated"));
        Assert.True(payload.Has("deviceId", deviceId));
    }

    [Fact]
    public async Task DashboardMutationsEmitDashboardsConfigurationUpdates()
    {
        var homeId = await PostHomeWithBroker();
        var deviceId = await PostDevice(homeId);
        var widgetId = await PostButtonWidget(await PostBooleanOperation(deviceId));
        var dashboardId = await PostDashboard(deviceId);
        var (client, _, updates) = await Connect(homeId: homeId);
        bool Dashboard(JsonObject p, string change) => p.Has("dashboardId", dashboardId) && p.Has("change", change) && p.Has("deviceId", deviceId);

        // update
        var patch = await client.PatchAsync($"{Paths.DashboardsPath}/{dashboardId}",
            RequestFactory.CreatePatchDashboard(deviceId, Guid.NewGuid().ToString(), Guid.NewGuid().ToString()).Serialize());
        Assert.True(patch.IsSuccessStatusCode);
        await updates.WaitFor(DevicesLiveEventNames.DeviceDashboardsConfigurationUpdate, p => Dashboard(p, "Updated"));
        updates.Clear();

        // set widget on dashboard
        await SetWidgetOnDashboard(dashboardId, widgetId);
        await updates.WaitFor(DevicesLiveEventNames.DeviceDashboardsConfigurationUpdate, p => Dashboard(p, "Updated"));
        updates.Clear();

        // remove widget from dashboard
        var removeWidget = await client.DeleteAsync($"{Paths.DashboardsPath}/{dashboardId}/widgets/{widgetId}");
        Assert.True(removeWidget.IsSuccessStatusCode);
        await updates.WaitFor(DevicesLiveEventNames.DeviceDashboardsConfigurationUpdate, p => Dashboard(p, "Updated"));

        // delete
        var delete = await client.DeleteAsync($"{Paths.DashboardsPath}/{dashboardId}");
        Assert.True(delete.IsSuccessStatusCode);
        var deleted = await updates.WaitFor(DevicesLiveEventNames.DeviceDashboardsConfigurationUpdate, p => Dashboard(p, "Deleted"));
        LiveUpdatesRecorder.AssertHasNoRoutingMetadata(deleted);
    }

    [Fact]
    public async Task ConfigurationEventsDoNotReachConnectionsOfOtherHomes()
    {
        var homeId = await PostHomeWithBroker();
        var deviceId = await PostDevice(homeId);
        var otherHomeId = await PostHomeWithBroker();
        var (_, _, updates) = await Connect(homeId: otherHomeId);

        await PostBooleanOperation(deviceId);

        await updates.AssertNotReceived(DevicesLiveEventNames.DeviceOperationsConfigurationUpdate, p => p.Has("deviceId", deviceId));
    }
}
