using MassTransit;
using Senswave.Devices.Application.Devices.Features.GetDevices;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.ShareDevices.Enums;
using Senswave.Integration.Homes.AccessibleHomes;

namespace Senswave.Devices.UnitTests.Devices;

[Trait("Collection", "UnitTests")]
public sealed class GetDevicesHandlerTests
{
    private readonly Mock<IRequestClient<AccessibleHomesRequest>> accessibleHomesClient = new();
    private readonly Mock<IDeviceQueryRepository> repository = new();
    private readonly GetDevicesHandler handler;

    public GetDevicesHandlerTests()
    {
        handler = new GetDevicesHandler(
            accessibleHomesClient.Object,
            repository.Object,
            Mock.Of<ILogger<GetDevicesHandler>>());
    }

    [Fact]
    public async Task Handle_FilteredInaccessibleHome_ReturnsFailureWithoutQueryingDevices()
    {
        SetupAccessibleHomes([]);

        var result = await handler.Handle(new GetDevicesQuery
        {
            UserId = Guid.NewGuid(),
            HomeId = Guid.NewGuid()
        }, CancellationToken.None);

        Assert.True(result.IsFailure);
        repository.Verify(item => item.GetDeviceSummaries(
            It.IsAny<IReadOnlyCollection<Guid>>(),
            It.IsAny<Guid?>(),
            It.IsAny<int>(),
            It.IsAny<int>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_GlobalScopeWithoutHomes_ReturnsRequestedEmptyPage()
    {
        SetupAccessibleHomes([]);

        var result = await handler.Handle(new GetDevicesQuery
        {
            UserId = Guid.NewGuid(),
            Page = 3,
            Size = 7
        }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Data.Items);
        Assert.Equal(3, result.Data.Page);
        Assert.Equal(7, result.Data.PageSize);
        Assert.Equal(0, result.Data.TotalCount);
        Assert.False(result.Data.CanCreate);
    }

    [Fact]
    public async Task Handle_GlobalScopeMapsHomeRoomPaginationAndPermissions()
    {
        var userId = Guid.NewGuid();
        var ownedHomeId = Guid.NewGuid();
        var sharedHomeId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var ownedDevice = CreateDevice(ownedHomeId, userId, roomId);
        var sharedDevice = CreateDevice(sharedHomeId, Guid.NewGuid());

        SetupAccessibleHomes([
            new AccessibleHome
            {
                Id = ownedHomeId,
                Name = "Owned home",
                Icon = "home",
                Rooms = [new AccessibleRoom { Id = roomId, Name = "Kitchen" }],
                IsOwner = true,
                CanManage = true
            },
            new AccessibleHome
            {
                Id = sharedHomeId,
                Name = "Shared home",
                Icon = "building",
                CanManage = false
            }
        ]);
        repository.Setup(item => item.CountDeviceSummaries(
            It.Is<IReadOnlyCollection<Guid>>(ids => ids.Count == 2 && ids.Contains(ownedHomeId) && ids.Contains(sharedHomeId)),
            null,
            It.IsAny<CancellationToken>())).ReturnsAsync(12);
        repository.Setup(item => item.GetDeviceSummaries(
            It.Is<IReadOnlyCollection<Guid>>(ids => ids.Count == 2),
            null,
            2,
            5,
            It.IsAny<CancellationToken>())).ReturnsAsync([ownedDevice, sharedDevice]);
        repository.Setup(item => item.GetDeviceSharingsForUser(
            userId,
            It.IsAny<List<Guid>>(),
            It.IsAny<CancellationToken>())).ReturnsAsync([]);

        var result = await handler.Handle(new GetDevicesQuery
        {
            UserId = userId,
            Page = 2,
            Size = 5
        }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(12, result.Data.TotalCount);
        Assert.True(result.Data.CanCreate);
        Assert.Equal(2, result.Data.Items.Count);

        var owned = result.Data.Items.Single(item => item.Id == ownedDevice.Id);
        Assert.True(owned.IsOwner);
        Assert.True(owned.CanManage);
        Assert.Equal("Owned home", owned.Home.Name);
        Assert.Equal("home", owned.Home.Icon);
        Assert.NotNull(owned.Room);
        Assert.Equal("Kitchen", owned.Room.Name);

        var shared = result.Data.Items.Single(item => item.Id == sharedDevice.Id);
        Assert.False(shared.IsOwner);
        Assert.False(shared.CanManage);
        Assert.Equal("Shared home", shared.Home.Name);
        Assert.Null(shared.Room);
    }

    [Fact]
    public async Task Handle_DeviceSharingOverridesHomeManagementPermission()
    {
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var managedDevice = CreateDevice(homeId, Guid.NewGuid());
        var displayOnlyDevice = CreateDevice(homeId, Guid.NewGuid());

        SetupAccessibleHomes([new AccessibleHome { Id = homeId, Name = "Managed home", CanManage = true }]);
        repository.Setup(item => item.CountDeviceSummaries(
            It.IsAny<IReadOnlyCollection<Guid>>(), null, It.IsAny<CancellationToken>())).ReturnsAsync(2);
        repository.Setup(item => item.GetDeviceSummaries(
            It.IsAny<IReadOnlyCollection<Guid>>(), null, 1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync([managedDevice, displayOnlyDevice]);
        repository.Setup(item => item.GetDeviceSharingsForUser(
            userId, It.IsAny<List<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Dictionary<Guid, DeviceSharingType>
            {
                [managedDevice.Id] = DeviceSharingType.Manage,
                [displayOnlyDevice.Id] = DeviceSharingType.Display
            });

        var result = await handler.Handle(new GetDevicesQuery { UserId = userId }, CancellationToken.None);

        Assert.True(result.Data.Items.Single(item => item.Id == managedDevice.Id).CanManage);
        Assert.False(result.Data.Items.Single(item => item.Id == displayOnlyDevice.Id).CanManage);
        repository.Verify(item => item.GetDevicesV2(
            It.IsAny<IReadOnlyCollection<Guid>>(),
            It.IsAny<Guid?>(),
            It.IsAny<int>(),
            It.IsAny<int>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ForwardsRoomFilterAndReturnsEmptyPageWithCount()
    {
        var homeId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        SetupAccessibleHomes([new AccessibleHome { Id = homeId, CanManage = true }]);
        repository.Setup(item => item.CountDeviceSummaries(
            It.IsAny<IReadOnlyCollection<Guid>>(), roomId, It.IsAny<CancellationToken>())).ReturnsAsync(0);
        repository.Setup(item => item.GetDeviceSummaries(
            It.IsAny<IReadOnlyCollection<Guid>>(), roomId, 1, 10, It.IsAny<CancellationToken>())).ReturnsAsync([]);

        var result = await handler.Handle(new GetDevicesQuery
        {
            UserId = Guid.NewGuid(),
            HomeId = homeId,
            RoomId = roomId
        }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Data.Items);
        Assert.Equal(0, result.Data.TotalCount);
        Assert.True(result.Data.CanCreate);
    }

    private void SetupAccessibleHomes(IReadOnlyCollection<AccessibleHome> homes)
    {
        var response = new Mock<Response<AccessibleHomesResponse>>();
        response.Setup(item => item.Message).Returns(new AccessibleHomesResponse { Items = homes });
        accessibleHomesClient.Setup(client => client.GetResponse<AccessibleHomesResponse>(
            It.IsAny<AccessibleHomesRequest>(), It.IsAny<CancellationToken>(), default)).ReturnsAsync(response.Object);
    }

    private static DeviceSummary CreateDevice(Guid homeId, Guid ownerId, Guid? roomId = null) => new()
    {
        Id = Guid.NewGuid(),
        HomeId = homeId,
        HomeOwnerId = ownerId,
        RoomId = roomId,
        Name = $"Device {Guid.NewGuid():N}",
        Icon = "bulb",
        CreatedAtUtc = DateTime.UtcNow,
        UpdatedAtUtc = DateTime.UtcNow
    };
}
