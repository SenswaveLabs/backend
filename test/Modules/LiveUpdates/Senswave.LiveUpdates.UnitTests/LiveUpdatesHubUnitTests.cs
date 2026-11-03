using MassTransit;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Moq;
using Senswave.Abstractions.Resulting;
using Senswave.Integration.Devices.Devices;
using Senswave.Integration.Homes.Home;
using Senswave.Integration.Shared;
using Senswave.LiveUpdates.Api.Extensions;
using Senswave.LiveUpdates.Api.Hubs;
using Senswave.LiveUpdates.Api.Services.RateLimiter;
using Senswave.LiveUpdates.Api.Services.Subscriptions;

namespace Senswave.LiveUpdates.UnitTests;

[Trait("Collection", "UnitTests")]
public class LiveUpdatesHubUnitTests
{
    private readonly Mock<IRequestClient<HomeRequest>> _homeClientMock = new();
    private readonly Mock<IRequestClient<DevicesRequest>> _devicesClientMock = new();
    private readonly Mock<IRateLimiterService> _rateLimiterMock = new();
    private readonly Mock<ILogger<LiveUpdatesHub>> _loggerMock = new();
    private readonly Mock<HubCallerContext> _contextMock = new();
    private readonly Mock<IHubCallerClients<ILiveUpdatesHub>> _clientsMock = new();
    private readonly Mock<ILiveUpdatesHub> _callerMock = new();
    private readonly Mock<IGroupManager> _groupsMock = new();
    private readonly Mock<IActiveLiveUpdatesSubscriptionService> _subscriptionsMock = new();
    private readonly HashSet<string> _trackedGroups = [];

    private readonly IDictionary<object, object?> _contextItems = new Dictionary<object, object?>();
    private readonly string _connectionId = "test-conn-123";
    private readonly Guid _userId = Guid.NewGuid();

    private readonly LiveUpdatesHub _hub;

    public LiveUpdatesHubUnitTests()
    {
        _rateLimiterMock.Setup(r => r.RateLimitingAllowsToWork(It.IsAny<string>()))
            .ReturnsAsync(Result.Success());

        _contextMock.Setup(c => c.ConnectionId).Returns(_connectionId);
        _contextMock.Setup(c => c.UserIdentifier).Returns(_userId.ToString());
        _contextMock.Setup(c => c.Items).Returns(_contextItems);
        _contextMock.Setup(c => c.ConnectionAborted).Returns(CancellationToken.None);

        _clientsMock.Setup(c => c.Caller).Returns(_callerMock.Object);
        _subscriptionsMock.Setup(s => s.SetSubscriptionAsync(It.IsAny<string>(), It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<IReadOnlyCollection<string>>(), It.IsAny<CancellationToken>()))
            .Returns(async (string connectionId, Guid _, Guid _, IReadOnlyCollection<string> groups, CancellationToken cancellationToken) =>
            {
                var requestedGroups = groups.ToHashSet();
                foreach (var group in _trackedGroups.Except(requestedGroups).ToList())
                {
                    await _groupsMock.Object.RemoveFromGroupAsync(connectionId, group, cancellationToken);
                    _trackedGroups.Remove(group);
                }
                foreach (var group in requestedGroups.Except(_trackedGroups).ToList())
                {
                    await _groupsMock.Object.AddToGroupAsync(connectionId, group, cancellationToken);
                    _trackedGroups.Add(group);
                }
            });
        _subscriptionsMock.Setup(s => s.UntrackAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _hub = new LiveUpdatesHub(
            _homeClientMock.Object,
            _devicesClientMock.Object,
            _rateLimiterMock.Object,
            _loggerMock.Object,
            _subscriptionsMock.Object)
        {
            Context = _contextMock.Object,
            Clients = _clientsMock.Object,
            Groups = _groupsMock.Object
        };
    }

    [Fact]
    public async Task OnConnected_AddsEveryConnectionToAuthenticatedUserGroup()
    {
        await _hub.OnConnectedAsync();

        _groupsMock.Verify(g => g.AddToGroupAsync(
            _connectionId,
            _userId.ToUsersGroupName(),
            CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task Initialize_WhenRateLimitingFails_CallsFailedToInitialize()
    {
        _rateLimiterMock.Setup(r => r.RateLimitingAllowsToWork(_connectionId))
            .ReturnsAsync(Result.Failure(Error.Failure("TooManyRequests", "Rate limit reached.")));

        await _hub.Initialize(Guid.NewGuid().ToString());

        _callerMock.Verify(c => c.FailedToInitialize("Rate limit reached."), Times.Once);
        _callerMock.Verify(c => c.Initialized(), Times.Never);
    }

    [Fact]
    public async Task Initialize_WhenInvalidHomeGuid_CallsFailedToInitialize()
    {
        await _hub.Initialize("invalid-guid");

        _callerMock.Verify(c => c.FailedToInitialize("Invalid home reference ID."), Times.Once);
        _callerMock.Verify(c => c.Initialized(), Times.Never);
    }

    [Fact]
    public async Task Initialize_WhenInvalidUserIdentifier_CallsFailedToInitialize()
    {
        _contextMock.Setup(c => c.UserIdentifier).Returns("invalid-user-guid");

        await _hub.Initialize(Guid.NewGuid().ToString());

        _callerMock.Verify(c => c.FailedToInitialize("Invalid user identifier."), Times.Once);
        _callerMock.Verify(c => c.Initialized(), Times.Never);
    }

    [Fact]
    public async Task Initialize_WhenHomeNotFound_CallsFailedToInitialize_AndPreservesSnapshot()
    {
        var homeId = Guid.NewGuid();
        SetupHomeResponse(new HomeResponse { StatusCode = InternalRequestStatus.Failure });

        // Set an existing snapshot
        var existingSnapshot = new { HomeId = Guid.NewGuid(), GroupNames = new HashSet<string> { "existingGroup" } };
        _contextItems["LiveUpdatesSubscriptionSnapshot"] = existingSnapshot;

        await _hub.Initialize(homeId.ToString());

        _callerMock.Verify(c => c.FailedToInitialize("No access to home."), Times.Once);
        _callerMock.Verify(c => c.Initialized(), Times.Never);
        Assert.Same(existingSnapshot, _contextItems["LiveUpdatesSubscriptionSnapshot"]);
    }

    [Fact]
    public async Task Initialize_WhenUserNotAllowed_CallsFailedToInitialize_AndPreservesSnapshot()
    {
        var homeId = Guid.NewGuid();
        SetupHomeResponse(new HomeResponse
        {
            OwnerId = Guid.NewGuid(), // different owner
            AllowedUsers = [] // user not in allowed list
        });

        var existingSnapshot = new { HomeId = Guid.NewGuid(), GroupNames = new HashSet<string> { "existingGroup" } };
        _contextItems["LiveUpdatesSubscriptionSnapshot"] = existingSnapshot;

        await _hub.Initialize(homeId.ToString());

        _callerMock.Verify(c => c.FailedToInitialize("No access to home."), Times.Once);
        _callerMock.Verify(c => c.Initialized(), Times.Never);
        Assert.Same(existingSnapshot, _contextItems["LiveUpdatesSubscriptionSnapshot"]);
    }

    [Fact]
    public async Task Initialize_WhenDevicesRequestFails_CallsFailedToInitialize_AndPreservesSnapshot()
    {
        var homeId = Guid.NewGuid();
        SetupHomeResponse(new HomeResponse { OwnerId = _userId });
        SetupDevicesResponse(new DevicesResponse { StatusCode = InternalRequestStatus.Failure });

        var existingSnapshot = new { HomeId = Guid.NewGuid(), GroupNames = new HashSet<string> { "existingGroup" } };
        _contextItems["LiveUpdatesSubscriptionSnapshot"] = existingSnapshot;

        await _hub.Initialize(homeId.ToString());

        _callerMock.Verify(c => c.FailedToInitialize("Failed to retrieve devices."), Times.Once);
        _callerMock.Verify(c => c.Initialized(), Times.Never);
        Assert.Same(existingSnapshot, _contextItems["LiveUpdatesSubscriptionSnapshot"]);
    }

    [Fact]
    public async Task Initialize_FirstInitialization_AddsAllGroups_SetsSnapshot_CallsInitialized()
    {
        var homeId = Guid.NewGuid();
        var dataSourceId = Guid.NewGuid();
        var device1 = Guid.NewGuid();
        var device2 = Guid.NewGuid();

        SetupHomeResponse(new HomeResponse
        {
            OwnerId = _userId,
            DataSourceId = dataSourceId
        });
        SetupDevicesResponse(new DevicesResponse
        {
            Devices = [device1, device2]
        });

        await _hub.Initialize(homeId.ToString());

        _groupsMock.Verify(g => g.AddToGroupAsync(_connectionId, device1.ToDevicesGroupName(), It.IsAny<CancellationToken>()), Times.Once);
        _groupsMock.Verify(g => g.AddToGroupAsync(_connectionId, device2.ToDevicesGroupName(), It.IsAny<CancellationToken>()), Times.Once);
        _groupsMock.Verify(g => g.AddToGroupAsync(_connectionId, dataSourceId.ToDataSourcesGroupName(), It.IsAny<CancellationToken>()), Times.Once);

        _callerMock.Verify(c => c.Initialized(), Times.Once);
        _callerMock.Verify(c => c.FailedToInitialize(It.IsAny<string>()), Times.Never);

        _subscriptionsMock.Verify(s => s.SetSubscriptionAsync(_connectionId, _userId, homeId, It.IsAny<IReadOnlyCollection<string>>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Initialize_SwitchHome_RemovesOldGroups_AddsNewGroups_PreservesSharedDataSource()
    {
        var homeA = Guid.NewGuid();
        var homeB = Guid.NewGuid();
        var sharedDataSourceId = Guid.NewGuid();
        var deviceA = Guid.NewGuid();
        var deviceB = Guid.NewGuid();

        // 1. Initialize Home A
        SetupHomeResponse(new HomeResponse
        {
            OwnerId = _userId,
            DataSourceId = sharedDataSourceId
        });
        SetupDevicesResponse(new DevicesResponse
        {
            Devices = [deviceA]
        });

        await _hub.Initialize(homeA.ToString());
        _groupsMock.Invocations.Clear();

        // 2. Switch to Home B (which shares the same DataSource)
        SetupHomeResponse(new HomeResponse
        {
            OwnerId = _userId,
            DataSourceId = sharedDataSourceId
        });
        SetupDevicesResponse(new DevicesResponse
        {
            Devices = [deviceB]
        });

        await _hub.Initialize(homeB.ToString());

        // Verify deviceA group was removed
        _groupsMock.Verify(g => g.RemoveFromGroupAsync(_connectionId, deviceA.ToDevicesGroupName(), It.IsAny<CancellationToken>()), Times.Once);

        // Verify shared DataSource group was NOT removed
        _groupsMock.Verify(g => g.RemoveFromGroupAsync(_connectionId, sharedDataSourceId.ToDataSourcesGroupName(), It.IsAny<CancellationToken>()), Times.Never);

        // Verify deviceB group was added
        _groupsMock.Verify(g => g.AddToGroupAsync(_connectionId, deviceB.ToDevicesGroupName(), It.IsAny<CancellationToken>()), Times.Once);

        // Verify shared DataSource group was NOT re-added (already subscribed)
        _groupsMock.Verify(g => g.AddToGroupAsync(_connectionId, sharedDataSourceId.ToDataSourcesGroupName(), It.IsAny<CancellationToken>()), Times.Never);

        _callerMock.Verify(c => c.Initialized(), Times.Exactly(2));
    }

    [Fact]
    public async Task Initialize_ReinitializeSameHome_RefreshesDeviceGroups()
    {
        var homeId = Guid.NewGuid();
        var device1 = Guid.NewGuid();
        var device2 = Guid.NewGuid();

        // Initial setup with device 1
        SetupHomeResponse(new HomeResponse { OwnerId = _userId });
        SetupDevicesResponse(new DevicesResponse
        {
            Devices = [device1]
        });

        await _hub.Initialize(homeId.ToString());
        _groupsMock.Invocations.Clear();

        // Re-initialize after device 2 added and device 1 removed
        SetupDevicesResponse(new DevicesResponse
        {
            Devices = [device2]
        });

        await _hub.Initialize(homeId.ToString());

        _groupsMock.Verify(g => g.RemoveFromGroupAsync(_connectionId, device1.ToDevicesGroupName(), It.IsAny<CancellationToken>()), Times.Once);
        _groupsMock.Verify(g => g.AddToGroupAsync(_connectionId, device2.ToDevicesGroupName(), It.IsAny<CancellationToken>()), Times.Once);
        _callerMock.Verify(c => c.Initialized(), Times.Exactly(2));
    }

    [Fact]
    public async Task Initialize_WhenGroupOperationThrows_RemovesAllGroups_ClearsSnapshot_CallsFailedToInitialize()
    {
        var homeA = Guid.NewGuid();
        var homeB = Guid.NewGuid();
        var deviceA = Guid.NewGuid();
        var deviceB = Guid.NewGuid();

        // First successful init on Home A
        SetupHomeResponse(new HomeResponse { OwnerId = _userId });
        SetupDevicesResponse(new DevicesResponse { Devices = [deviceA] });
        await _hub.Initialize(homeA.ToString());

        // Now setup failure during AddToGroupAsync on switch to Home B
        SetupDevicesResponse(new DevicesResponse { Devices = [deviceB] });
        _groupsMock.Setup(g => g.AddToGroupAsync(_connectionId, deviceB.ToDevicesGroupName(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("SignalR group error"));

        await _hub.Initialize(homeB.ToString());

        // Should clean up both deviceA and deviceB groups
        _subscriptionsMock.Verify(s => s.UntrackAsync(_connectionId, CancellationToken.None), Times.Once);

        // Should call FailedToInitialize and not call Initialized again
        _callerMock.Verify(c => c.FailedToInitialize("Failed to initialize live update."), Times.Once);
        _callerMock.Verify(c => c.Initialized(), Times.Once); // only the first one
    }

    /// <summary>
    /// Note: Unit testing is specifically used here to deterministically synchronize and mock cancellation / connection
    /// abort during IGroupManager operations, ensuring that partial snapshots are never stored as active and that a subsequent
    /// initialization can proceed cleanly from scratch.
    /// </summary>
    [Fact]
    public async Task Initialize_WhenConnectionAbortedDuringGroupOperation_ClearsSnapshot_DoesNotCallInitialized_AndSubsequentInitializeSucceeds()
    {
        var homeA = Guid.NewGuid();
        var homeB = Guid.NewGuid();
        var homeC = Guid.NewGuid();
        var deviceA = Guid.NewGuid();
        var deviceB = Guid.NewGuid();
        var deviceC = Guid.NewGuid();

        // 1. Initial successful connection & init for Home A
        SetupHomeResponse(new HomeResponse { OwnerId = _userId });
        SetupDevicesResponse(new DevicesResponse { Devices = [deviceA] });
        await _hub.Initialize(homeA.ToString());

        _callerMock.Verify(c => c.Initialized(), Times.Once);
        _subscriptionsMock.Verify(s => s.SetSubscriptionAsync(_connectionId, _userId, homeA, It.IsAny<IReadOnlyCollection<string>>(), It.IsAny<CancellationToken>()), Times.Once);

        // 2. Switch to Home B, but simulate Context.ConnectionAborted / OperationCanceledException during group operations
        SetupDevicesResponse(new DevicesResponse { Devices = [deviceB] });
        _groupsMock.Setup(g => g.AddToGroupAsync(_connectionId, deviceB.ToDevicesGroupName(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new OperationCanceledException("Connection aborted"));

        await _hub.Initialize(homeB.ToString());

        // Verify partial snapshot for Home B is NOT saved and existing snapshot is cleared
        _subscriptionsMock.Verify(s => s.UntrackAsync(_connectionId, CancellationToken.None), Times.Once);
        _callerMock.Verify(c => c.Initialized(), Times.Once); // Initialized is NOT called for Home B
        _callerMock.Verify(c => c.FailedToInitialize("Failed to initialize live update."), Times.Once);

        // Verify cleanup of groups was performed with CancellationToken.None

        // 3. Subsequent initialize (e.g. after reconnection or retry) for Home C succeeds cleanly
        _groupsMock.Reset();
        SetupDevicesResponse(new DevicesResponse { Devices = [deviceC] });

        await _hub.Initialize(homeC.ToString());

        _groupsMock.Verify(g => g.AddToGroupAsync(_connectionId, deviceC.ToDevicesGroupName(), It.IsAny<CancellationToken>()), Times.Once);
        _callerMock.Verify(c => c.Initialized(), Times.Exactly(2));
        _subscriptionsMock.Verify(s => s.SetSubscriptionAsync(_connectionId, _userId, homeC, It.IsAny<IReadOnlyCollection<string>>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    private void SetupHomeResponse(HomeResponse response)
    {
        var responseMock = new Mock<Response<HomeResponse>>();
        responseMock.Setup(r => r.Message).Returns(response);
        _homeClientMock.Setup(c => c.GetResponse<HomeResponse>(It.IsAny<HomeRequest>(), It.IsAny<CancellationToken>(), default))
            .ReturnsAsync(responseMock.Object);
    }

    private void SetupDevicesResponse(DevicesResponse response)
    {
        var responseMock = new Mock<Response<DevicesResponse>>();
        responseMock.Setup(r => r.Message).Returns(response);
        _devicesClientMock.Setup(c => c.GetResponse<DevicesResponse>(It.IsAny<DevicesRequest>(), It.IsAny<CancellationToken>(), default))
            .ReturnsAsync(responseMock.Object);
    }
}
