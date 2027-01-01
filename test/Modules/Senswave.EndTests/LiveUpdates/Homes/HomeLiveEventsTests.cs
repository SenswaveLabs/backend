using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Integration.DataTransfer.Devices;
using Senswave.LiveUpdates.Api.Events.Devices;
using Senswave.LiveUpdates.Api.Events.Homes;
using Senswave.TestInfrastructure.LiveUpdates;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.EndTests.LiveUpdates.Homes;

/// <summary>
/// HomeChangedEvent (metadata, rooms, topology) delivered to the home's subscribers / owner.
/// </summary>
[Collection(LiveUpdatesTestDefaults.Collection)]
[Trait("Collection", "EndTest")]
public class HomeLiveEventsTests(BaseTestEnvironment factory) : BaseLiveEventsTest(factory)
{
    [Fact]
    public async Task RenamingHomeEmitsHomeMetadataUpdate()
    {
        var homeId = await PostHomeWithBroker();
        var (client, _, updates) = await Connect(homeId: homeId);
        var name = $"Home {Guid.NewGuid():N}"[..20];

        var response = await client.PatchAsync($"{Paths.HomesPath}/{homeId}", RequestFactory.CreatePatchHome(name: name).Serialize());
        Assert.True(response.IsSuccessStatusCode);

        var payload = await updates.WaitFor(HomesLiveEventNames.HomeMetadataUpdate, p => p.Has("homeId", homeId));
        Assert.NotNull(payload["eventId"]);
        Assert.NotNull(payload["occurredAtUtc"]);
        LiveUpdatesRecorder.AssertHasNoRoutingMetadata(payload);

        var home = await client.GetStringAsync($"{Paths.HomesPath}/{homeId}");
        Assert.Contains(name, home);
    }

    [Fact]
    public async Task UpdatingAndDeletingRoomEmitsHomeRoomsUpdates()
    {
        var homeId = await PostHomeWithBroker();
        var roomId = await PostRoom(homeId);
        var (client, _, updates) = await Connect(homeId: homeId);

        var patch = await client.PatchAsync(Paths.RoomPath(homeId, roomId), RequestFactory.CreatePatchRoom($"Room {Guid.NewGuid():N}"[..15]).Serialize());
        Assert.True(patch.IsSuccessStatusCode);
        var updated = await updates.WaitFor(HomesLiveEventNames.HomeRoomsUpdate, p => p.Has("roomId", roomId) && p.Has("change", "Updated"));
        Assert.True(updated.Has("homeId", homeId));

        var delete = await client.DeleteAsync(Paths.RoomPath(homeId, roomId));
        Assert.True(delete.IsSuccessStatusCode);
        var deleted = await updates.WaitFor(HomesLiveEventNames.HomeRoomsUpdate, p => p.Has("roomId", roomId) && p.Has("change", "Deleted"));
        LiveUpdatesRecorder.AssertHasNoRoutingMetadata(deleted);
    }

    [Fact]
    public async Task DeletingHomeEmitsHomesTopologyDeletedToOwner()
    {
        var homeId = await PostHome();
        var (client, _, updates) = await Connect();

        var response = await client.DeleteAsync($"{Paths.HomesPath}/{homeId}");
        Assert.True(response.IsSuccessStatusCode);

        var payload = await updates.WaitFor(HomesLiveEventNames.HomesTopologyUpdate, p => p.Has("homeId", homeId) && p.Has("change", "Deleted"));
        LiveUpdatesRecorder.AssertHasNoRoutingMetadata(payload);
    }

    [Fact]
    public async Task DeletingHomeWithDeviceStopsTheEventsOfTheDevice()
    {
        // Arrange
        const string deviceTileUpdate = "deviceTileActionUpdate";
        var homeId = await PostHomeWithBroker();
        var deviceId = await PostDevice(homeId);
        var (client, _, updates) = await Connect(homeId: homeId);
        await PublishTileAction(deviceId);
        await updates.WaitFor(deviceTileUpdate, p => p.Has("deviceId", deviceId));
        updates.Clear();

        // Act
        var response = await client.DeleteAsync($"{Paths.HomesPath}/{homeId}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await updates.WaitFor(DevicesLiveEventNames.HomeAccessRevoked, p => p.Has("homeId", homeId));
        await updates.WaitFor(HomesLiveEventNames.HomesTopologyUpdate, p => p.Has("homeId", homeId) && p.Has("change", "Deleted"));

        await PublishTileAction(deviceId);
        await updates.AssertNotReceived(deviceTileUpdate, p => p.Has("deviceId", deviceId));
    }

    [Fact]
    public async Task HomeMetadataUpdateDoesNotReachConnectionsOfOtherHomes()
    {
        var homeId = await PostHomeWithBroker();
        var otherHomeId = await PostHomeWithBroker();
        var (client, _, updates) = await Connect(homeId: otherHomeId);

        var response = await client.PatchAsync($"{Paths.HomesPath}/{homeId}", RequestFactory.CreatePatchHome(name: $"Renamed {Guid.NewGuid():N}"[..20]).Serialize());
        Assert.True(response.IsSuccessStatusCode);

        await updates.AssertNotReceived(HomesLiveEventNames.HomeMetadataUpdate, p => p.Has("homeId", homeId));
    }

    private async Task PublishTileAction(Guid deviceId)
    {
        using var scope = Factory.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IPublishMessageBus>().Publish(new DeviceTileActionEvent { DeviceId = deviceId });
    }
}
