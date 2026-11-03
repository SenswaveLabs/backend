using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Integration.DataTransfer.Devices;
using Senswave.LiveUpdates.Api.Events.Devices;
using Senswave.LiveUpdates.Api.Events.Homes;
using Senswave.LiveUpdates.EndTests.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestEnvironments.Common;

namespace Senswave.LiveUpdates.EndTests.Homes;

/// <summary>
/// HomeChangedEvent (sharing invitations, sharings, topology) and HomeAccessRevokedEvent
/// delivered to the owner and the friend.
/// </summary>
[Collection(GlobalUsings.LiveUpdatesCollection)]
[Trait("Collection", "EndTest")]
public class HomeSharingLiveEventsTests(BaseTestEnvironment factory) : BaseLiveEventsTest(factory)
{
    private const string DeviceTileUpdate = "deviceTileActionUpdate";

    [Fact]
    public async Task InvitingFriendEmitsInvitationCreatedToOwnerAndFriend()
    {
        var homeId = await PostHome();
        var (_, _, ownerUpdates) = await Connect();
        var (_, _, friendUpdates) = await Connect(asFriend: true);

        await InviteFriend(homeId);

        var ownerPayload = await ownerUpdates.WaitFor(HomesLiveEventNames.HomeSharingInvitationsUpdate, p => p.Has("homeId", homeId) && p.Has("change", "Created"));
        var friendPayload = await friendUpdates.WaitFor(HomesLiveEventNames.HomeSharingInvitationsUpdate, p => p.Has("homeId", homeId) && p.Has("change", "Created"));
        Assert.Equal(ownerPayload["eventId"]?.ToString(), friendPayload["eventId"]?.ToString());
        Assert.NotNull(ownerPayload["invitationId"]);
        LiveUpdatesRecorder.AssertHasNoRoutingMetadata(ownerPayload);
    }

    [Fact]
    public async Task AcceptingInvitationEmitsSharingCreatedInvitationDeletedAndFriendTopology()
    {
        var homeId = await PostHome();
        var invitation = await InviteFriend(homeId);
        var (_, _, ownerUpdates) = await Connect();
        var (friend, _, friendUpdates) = await Connect(asFriend: true);

        await AcceptInvitation(friend, invitation.Password);

        await ownerUpdates.WaitFor(HomesLiveEventNames.HomeSharingsUpdate, p => p.Has("homeId", homeId) && p.Has("change", "Created"));
        await ownerUpdates.WaitFor(HomesLiveEventNames.HomeSharingInvitationsUpdate, p => p.Has("homeId", homeId) && p.Has("change", "Deleted"));
        var topology = await friendUpdates.WaitFor(HomesLiveEventNames.HomesTopologyUpdate, p => p.Has("homeId", homeId) && p.Has("change", "Created"));
        LiveUpdatesRecorder.AssertHasNoRoutingMetadata(topology);

        var friendHome = await friend.GetAsync($"{Paths.HomesPath}/{homeId}");
        Assert.True(friendHome.IsSuccessStatusCode);
    }

    [Fact]
    public async Task DeletingSharingRevokesFriendAccessAndStopsItsHomeEvents()
    {
        var homeId = await PostHomeWithBroker();
        var deviceId = await PostDevice(homeId);
        await PrepareHomeSharingForAdmin(homeId);
        var (owner, _, ownerUpdates) = await Connect();
        var (_, _, friendUpdates) = await Connect(asFriend: true, homeId: homeId);
        await PublishTileAction(deviceId);
        await friendUpdates.WaitFor(DeviceTileUpdate, p => p.Has("deviceId", deviceId));

        var response = await owner.DeleteAsync($"{Paths.HomesPath}/sharings/{await GetHomeSharingId(owner, homeId)}");
        Assert.True(response.IsSuccessStatusCode);

        await AssertAccessRevoked(friendUpdates, homeId, deviceId);
        await ownerUpdates.WaitFor(HomesLiveEventNames.HomeSharingsUpdate, p => p.Has("homeId", homeId) && p.Has("change", "Deleted"));
    }

    [Fact]
    public async Task LeavingSharingRevokesFriendAccessAndStopsItsHomeEvents()
    {
        var homeId = await PostHomeWithBroker();
        var deviceId = await PostDevice(homeId);
        await PrepareHomeSharingForAdmin(homeId);
        var (_, _, ownerUpdates) = await Connect();
        var (friend, _, friendUpdates) = await Connect(asFriend: true, homeId: homeId);
        await PublishTileAction(deviceId);
        await friendUpdates.WaitFor(DeviceTileUpdate, p => p.Has("deviceId", deviceId));

        var response = await friend.DeleteAsync($"{Paths.HomesPath}/sharings/leave/{homeId}");
        Assert.True(response.IsSuccessStatusCode);

        await AssertAccessRevoked(friendUpdates, homeId, deviceId);
        await ownerUpdates.WaitFor(HomesLiveEventNames.HomeSharingsUpdate, p => p.Has("homeId", homeId) && p.Has("change", "Deleted"));
    }

    [Fact]
    public async Task DeletingSharedHomeRevokesFriendAccess()
    {
        var homeId = await PostHomeWithBroker();
        await PrepareHomeSharingForAdmin(homeId);
        var (owner, _, _) = await Connect();
        var (_, _, friendUpdates) = await Connect(asFriend: true, homeId: homeId);

        var response = await owner.DeleteAsync($"{Paths.HomesPath}/{homeId}");
        Assert.True(response.IsSuccessStatusCode);

        var revoked = await friendUpdates.WaitFor(DevicesLiveEventNames.HomeAccessRevoked, p => p.Has("homeId", homeId));
        Assert.Equal([nameof(homeId)], revoked.Select(p => p.Key));
        await friendUpdates.WaitFor(HomesLiveEventNames.HomesTopologyUpdate, p => p.Has("homeId", homeId) && p.Has("change", "Deleted"));
    }

    private async Task AssertAccessRevoked(LiveUpdatesRecorder friendUpdates, Guid homeId, Guid deviceId)
    {
        var revoked = await friendUpdates.WaitFor(DevicesLiveEventNames.HomeAccessRevoked, p => p.Has("homeId", homeId));
        Assert.Equal([nameof(homeId)], revoked.Select(p => p.Key));
        await friendUpdates.WaitFor(HomesLiveEventNames.HomesTopologyUpdate, p => p.Has("homeId", homeId) && p.Has("change", "Deleted"));

        // the server dropped the friend's home subscription: device events of that home no longer arrive
        friendUpdates.Clear();
        await PublishTileAction(deviceId);
        await friendUpdates.AssertNotReceived(DeviceTileUpdate, p => p.Has("deviceId", deviceId));
    }

    private async Task PublishTileAction(Guid deviceId)
    {
        using var scope = Factory.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IPublishMessageBus>().Publish(new DeviceTileActionEvent { DeviceId = deviceId });
    }
}
