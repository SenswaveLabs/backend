using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Moq;
using Senswave.LiveUpdates.Api.Events.Devices;
using Senswave.LiveUpdates.Api.Extensions;
using Senswave.LiveUpdates.Api.Hubs;
using Senswave.LiveUpdates.Api.Services.Subscriptions;
using System.Text.Json.Nodes;

namespace Senswave.LiveUpdates.UnitTests.Services;

public class ActiveLiveUpdatesSubscriptionServiceTests
{
    private readonly Mock<IHubContext<LiveUpdatesHub, ILiveUpdatesHub>> _hubContextMock = new();
    private readonly Mock<IGroupManager> _groupManagerMock = new();
    private readonly Mock<IHubClients<ILiveUpdatesHub>> _hubClientsMock = new();
    private readonly Mock<ILiveUpdatesHub> _callerMock = new();
    private readonly Mock<ILogger<ActiveLiveUpdatesSubscriptionService>> _loggerMock = new();
    private readonly ActiveLiveUpdatesSubscriptionService _service;

    public ActiveLiveUpdatesSubscriptionServiceTests()
    {
        _hubContextMock.Setup(h => h.Groups).Returns(_groupManagerMock.Object);
        _hubContextMock.Setup(h => h.Clients).Returns(_hubClientsMock.Object);
        _hubClientsMock.Setup(c => c.Client(It.IsAny<string>())).Returns(_callerMock.Object);

        _service = new ActiveLiveUpdatesSubscriptionService(_hubContextMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task SetSubscriptionAsync_AddsAndRemovesGroupsCorrectly()
    {
        var connectionId = "conn-1";
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();

        // Initial setup
        await _service.SetSubscriptionAsync(connectionId, userId, homeId, ["group-1", "group-2"], CancellationToken.None);

        _groupManagerMock.Verify(g => g.AddToGroupAsync(connectionId, "group-1", It.IsAny<CancellationToken>()), Times.Once);
        _groupManagerMock.Verify(g => g.AddToGroupAsync(connectionId, "group-2", It.IsAny<CancellationToken>()), Times.Once);

        // Update with group-2 removed and group-3 added
        await _service.SetSubscriptionAsync(connectionId, userId, homeId, ["group-1", "group-3"], CancellationToken.None);

        _groupManagerMock.Verify(g => g.RemoveFromGroupAsync(connectionId, "group-2", It.IsAny<CancellationToken>()), Times.Once);
        _groupManagerMock.Verify(g => g.AddToGroupAsync(connectionId, "group-3", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UntrackAsync_RemovesAllGroupsAndCleansUp()
    {
        var connectionId = "conn-2";
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();

        await _service.SetSubscriptionAsync(connectionId, userId, homeId, ["group-1", "group-2"], CancellationToken.None);
        await _service.UntrackAsync(connectionId, CancellationToken.None);

        _groupManagerMock.Verify(g => g.RemoveFromGroupAsync(connectionId, "group-1", It.IsAny<CancellationToken>()), Times.Once);
        _groupManagerMock.Verify(g => g.RemoveFromGroupAsync(connectionId, "group-2", It.IsAny<CancellationToken>()), Times.Once);

        // Calling untrack again should be a no-op since it's already removed
        await _service.UntrackAsync(connectionId, CancellationToken.None);
        _groupManagerMock.Verify(g => g.RemoveFromGroupAsync(connectionId, "group-1", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ApplyDeviceTopologyChange_AddsDeviceGroupWhenNotDeleted()
    {
        var connectionId = "conn-3";
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var deviceId = Guid.NewGuid();

        await _service.SetSubscriptionAsync(connectionId, userId, homeId, [], CancellationToken.None);

        var recipients = await _service.ApplyDeviceTopologyChange(homeId, deviceId, isDeleted: false, CancellationToken.None);

        _groupManagerMock.Verify(g => g.AddToGroupAsync(connectionId, deviceId.ToDevicesGroupName(), It.IsAny<CancellationToken>()), Times.Once);
        Assert.Equal([connectionId], recipients);
        _callerMock.Verify(c => c.Update(DevicesLiveEventNames.DevicesTopologyUpdate, It.IsAny<JsonNode>()), Times.Never);
    }

    [Fact]
    public async Task ApplyDeviceTopologyChange_RemovesDeviceGroupWhenDeleted()
    {
        var connectionId = "conn-4";
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var deviceId = Guid.NewGuid();

        await _service.SetSubscriptionAsync(connectionId, userId, homeId, [deviceId.ToDevicesGroupName()], CancellationToken.None);

        var recipients = await _service.ApplyDeviceTopologyChange(homeId, deviceId, isDeleted: true, CancellationToken.None);

        _groupManagerMock.Verify(g => g.RemoveFromGroupAsync(connectionId, deviceId.ToDevicesGroupName(), It.IsAny<CancellationToken>()), Times.Once);
        Assert.Equal([connectionId], recipients);
        _callerMock.Verify(c => c.Update(DevicesLiveEventNames.DevicesTopologyUpdate, It.IsAny<JsonNode>()), Times.Never);
    }

    [Fact]
    public async Task ApplyDataSourceTopologyChange_UpdatesDataSourceGroupsAndNotifies()
    {
        var connectionId = "conn-5";
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var prevBrokerId = Guid.NewGuid();
        var nextBrokerId = Guid.NewGuid();

        await _service.SetSubscriptionAsync(connectionId, userId, homeId, [prevBrokerId.ToDataSourcesGroupName()], CancellationToken.None);

        await _service.ApplyDataSourceTopologyChange(homeId, prevBrokerId, nextBrokerId, CancellationToken.None);

        _groupManagerMock.Verify(g => g.RemoveFromGroupAsync(connectionId, prevBrokerId.ToDataSourcesGroupName(), It.IsAny<CancellationToken>()), Times.Once);
        _groupManagerMock.Verify(g => g.AddToGroupAsync(connectionId, nextBrokerId.ToDataSourcesGroupName(), It.IsAny<CancellationToken>()), Times.Once);
        _callerMock.Verify(c => c.Update(DevicesLiveEventNames.DevicesTopologyUpdate, It.IsAny<JsonNode>()), Times.Once);
    }

    [Fact]
    public async Task RevokeHomeAccess_RemovesGroupsAndSendsNotificationForMultipleConnections()
    {
        var conn1 = "conn-6a";
        var conn2 = "conn-6b";
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();

        await _service.SetSubscriptionAsync(conn1, userId, homeId, ["grp-1"], CancellationToken.None);
        await _service.SetSubscriptionAsync(conn2, userId, homeId, ["grp-2"], CancellationToken.None);

        await _service.RevokeHomeAccess(homeId, userId, CancellationToken.None);

        _groupManagerMock.Verify(g => g.RemoveFromGroupAsync(conn1, "grp-1", It.IsAny<CancellationToken>()), Times.Once);
        _groupManagerMock.Verify(g => g.RemoveFromGroupAsync(conn2, "grp-2", It.IsAny<CancellationToken>()), Times.Once);
        _callerMock.Verify(c => c.Update(DevicesLiveEventNames.HomeAccessRevoked, It.IsAny<JsonNode>()), Times.Exactly(2));
    }

    [Fact]
    public async Task RevokeHomeAccess_WhenRemoveFails_RetainsRegistryEntryAndThrowsAggregateException()
    {
        var conn = "conn-7";
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();

        await _service.SetSubscriptionAsync(conn, userId, homeId, ["failing-group"], CancellationToken.None);

        _groupManagerMock.Setup(g => g.RemoveFromGroupAsync(conn, "failing-group", It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("SignalR failure"));

        await Assert.ThrowsAsync<AggregateException>(() => _service.RevokeHomeAccess(homeId, userId, CancellationToken.None));

        // Untrack should still see the failing group because it wasn't successfully removed from subscription
        _groupManagerMock.Setup(g => g.RemoveFromGroupAsync(conn, "failing-group", It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        await _service.UntrackAsync(conn, CancellationToken.None);
        _groupManagerMock.Verify(g => g.RemoveFromGroupAsync(conn, "failing-group", It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task RevokeHomeAccess_ForDeletedHome_RemovesEveryUsersSubscription()
    {
        var homeId = Guid.NewGuid();
        var otherHomeId = Guid.NewGuid();
        await _service.SetSubscriptionAsync("owner", Guid.NewGuid(), homeId, [homeId.ToHomesGroupName()], CancellationToken.None);
        await _service.SetSubscriptionAsync("friend", Guid.NewGuid(), homeId, [homeId.ToHomesGroupName()], CancellationToken.None);
        await _service.SetSubscriptionAsync("other-home", Guid.NewGuid(), otherHomeId, [otherHomeId.ToHomesGroupName()], CancellationToken.None);

        await _service.RevokeHomeAccess(homeId, CancellationToken.None);

        _groupManagerMock.Verify(g => g.RemoveFromGroupAsync("owner", homeId.ToHomesGroupName(), It.IsAny<CancellationToken>()), Times.Once);
        _groupManagerMock.Verify(g => g.RemoveFromGroupAsync("friend", homeId.ToHomesGroupName(), It.IsAny<CancellationToken>()), Times.Once);
        _groupManagerMock.Verify(g => g.RemoveFromGroupAsync("other-home", otherHomeId.ToHomesGroupName(), It.IsAny<CancellationToken>()), Times.Never);
        _callerMock.Verify(c => c.Update(DevicesLiveEventNames.HomeAccessRevoked, It.IsAny<JsonNode>()), Times.Exactly(2));
    }

}
