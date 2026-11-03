using MassTransit;
using Senswave.Abstractions.Resulting;
using Senswave.Devices.Application.Devices.Features.DisplayDevicesV2;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.ShareDevices.Enums;
using Senswave.Integration.Homes.AccessibleHomes;

namespace Senswave.Devices.UnitTests.Devices;

[Trait("Collection", "UnitTests")]
public class DisplayDevicesV2HandlerTests
{
    private readonly Mock<IRequestClient<AccessibleHomesRequest>> _accessibleHomesClientMock = new();
    private readonly Mock<IDeviceQueryRepository> _queryRepositoryMock = new();
    private readonly Mock<IDeviceService> _interpreterMock = new();
    private readonly DisplayDevicesV2Handler _handler;

    public DisplayDevicesV2HandlerTests()
    {
        _handler = new DisplayDevicesV2Handler(
            _accessibleHomesClientMock.Object,
            _queryRepositoryMock.Object,
            _interpreterMock.Object,
            Mock.Of<ILogger<DisplayDevicesV2Handler>>());
    }

    [Fact]
    public async Task Handle_FilteredInaccessibleHome_ReturnsFailure()
    {
        var requestedHomeId = Guid.NewGuid();
        SetupAccessibleHomes([]);

        var result = await _handler.Handle(new DisplayDevicesV2Query
        {
            UserId = Guid.NewGuid(),
            HomeReferenceId = requestedHomeId
        }, CancellationToken.None);

        Assert.True(result.IsFailure);
    }

    [Fact]
    public async Task Handle_GlobalScopeWithoutHomes_ReturnsEmptyPage()
    {
        SetupAccessibleHomes([]);

        var result = await _handler.Handle(new DisplayDevicesV2Query
        {
            UserId = Guid.NewGuid(),
            Page = 2,
            Size = 7
        }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Data.Items);
        Assert.Equal(2, result.Data.Page);
        Assert.Equal(7, result.Data.PageSize);
        Assert.Equal(0, result.Data.TotalCount);
        Assert.False(result.Data.CanCreate);
    }

    [Fact]
    public async Task Handle_GlobalScopeUsesAllAccessibleHomesAndGlobalPagination()
    {
        var userId = Guid.NewGuid();
        var ownedHomeId = Guid.NewGuid();
        var sharedHomeId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var device = CreateDevice(sharedHomeId, Guid.NewGuid());

        SetupAccessibleHomes([
            new AccessibleHome { Id = ownedHomeId, Name = "Owned", IsOwner = true, CanManage = true },
            new AccessibleHome { Id = sharedHomeId, Name = "Shared", IsOwner = false, CanManage = false }
        ]);
        _queryRepositoryMock
            .Setup(repository => repository.CountDevicesForHomesV2(
                It.Is<IReadOnlyCollection<Guid>>(ids => ids.Count == 2 && ids.Contains(ownedHomeId) && ids.Contains(sharedHomeId)),
                roomId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(11);
        _queryRepositoryMock
            .Setup(repository => repository.GetDevicesV2(
                It.Is<IReadOnlyCollection<Guid>>(ids => ids.Count == 2),
                roomId,
                2,
                10,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([device]);
        _queryRepositoryMock
            .Setup(repository => repository.GetDeviceSharingsForUser(userId, It.IsAny<List<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        SetupInterpreter();

        var result = await _handler.Handle(new DisplayDevicesV2Query
        {
            UserId = userId,
            RoomId = roomId,
            Page = 2,
            Size = 10
        }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(11, result.Data.TotalCount);
        Assert.True(result.Data.CanCreate);
        var item = Assert.Single(result.Data.Items);
        Assert.Equal(sharedHomeId, item.HomeId);
        Assert.Equal("Shared", item.HomeName);
        Assert.False(item.CanManage);
    }

    [Fact]
    public async Task Handle_DeviceSharingOverridesHomeManagementPermission()
    {
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var manageDevice = CreateDevice(homeId, Guid.NewGuid());
        var displayDevice = CreateDevice(homeId, Guid.NewGuid());

        SetupAccessibleHomes([new AccessibleHome { Id = homeId, Name = "Managed home", CanManage = true }]);
        _queryRepositoryMock.Setup(repository => repository.CountDevicesForHomesV2(
            It.IsAny<IReadOnlyCollection<Guid>>(), null, It.IsAny<CancellationToken>())).ReturnsAsync(2);
        _queryRepositoryMock.Setup(repository => repository.GetDevicesV2(
            It.IsAny<IReadOnlyCollection<Guid>>(), null, 1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync([manageDevice, displayDevice]);
        _queryRepositoryMock.Setup(repository => repository.GetDeviceSharingsForUser(
            userId, It.IsAny<List<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Dictionary<Guid, DeviceSharingType>
            {
                [manageDevice.Id] = DeviceSharingType.Manage,
                [displayDevice.Id] = DeviceSharingType.Display
            });
        SetupInterpreter();

        var result = await _handler.Handle(new DisplayDevicesV2Query { UserId = userId }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data.Items.Single(item => item.Id == manageDevice.Id).CanManage);
        Assert.False(result.Data.Items.Single(item => item.Id == displayDevice.Id).CanManage);
    }

    [Fact]
    public async Task Handle_HomeOwnerOwnsAndCanManageDevice()
    {
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var device = CreateDevice(homeId, userId);

        SetupAccessibleHomes([new AccessibleHome { Id = homeId, Name = "Owned home", IsOwner = true, CanManage = true }]);
        _queryRepositoryMock.Setup(repository => repository.CountDevicesForHomesV2(
            It.IsAny<IReadOnlyCollection<Guid>>(), null, It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _queryRepositoryMock.Setup(repository => repository.GetDevicesV2(
            It.IsAny<IReadOnlyCollection<Guid>>(), null, 1, 10, It.IsAny<CancellationToken>())).ReturnsAsync([device]);
        _queryRepositoryMock.Setup(repository => repository.GetDeviceSharingsForUser(
            userId, It.IsAny<List<Guid>>(), It.IsAny<CancellationToken>())).ReturnsAsync([]);
        SetupInterpreter();

        var result = await _handler.Handle(new DisplayDevicesV2Query { UserId = userId }, CancellationToken.None);

        var item = Assert.Single(result.Data.Items);
        Assert.True(item.IsOwner);
        Assert.True(item.CanAct);
        Assert.True(item.CanManage);
        Assert.Equal("Owned home", item.HomeName);
    }

    [Fact]
    public async Task Handle_HomeDisplayWithoutOverride_CanActIsTrueAndCanManageIsFalse()
    {
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var device = CreateDevice(homeId, Guid.NewGuid());

        SetupAccessibleHomes([new AccessibleHome { Id = homeId, Name = "Display only home", IsOwner = false, CanManage = false }]);
        _queryRepositoryMock.Setup(repository => repository.CountDevicesForHomesV2(
            It.IsAny<IReadOnlyCollection<Guid>>(), null, It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _queryRepositoryMock.Setup(repository => repository.GetDevicesV2(
            It.IsAny<IReadOnlyCollection<Guid>>(), null, 1, 10, It.IsAny<CancellationToken>())).ReturnsAsync([device]);
        _queryRepositoryMock.Setup(repository => repository.GetDeviceSharingsForUser(
            userId, It.IsAny<List<Guid>>(), It.IsAny<CancellationToken>())).ReturnsAsync([]);
        SetupInterpreter();

        var result = await _handler.Handle(new DisplayDevicesV2Query { UserId = userId }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var item = Assert.Single(result.Data.Items);
        Assert.False(item.IsOwner);
        Assert.True(item.CanAct);
        Assert.False(item.CanManage);
    }

    [Fact]
    public async Task Handle_HomeManageWithoutOverride_CanActIsTrueAndCanManageIsTrue()
    {
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var device = CreateDevice(homeId, Guid.NewGuid());

        SetupAccessibleHomes([new AccessibleHome { Id = homeId, Name = "Manage home", IsOwner = false, CanManage = true }]);
        _queryRepositoryMock.Setup(repository => repository.CountDevicesForHomesV2(
            It.IsAny<IReadOnlyCollection<Guid>>(), null, It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _queryRepositoryMock.Setup(repository => repository.GetDevicesV2(
            It.IsAny<IReadOnlyCollection<Guid>>(), null, 1, 10, It.IsAny<CancellationToken>())).ReturnsAsync([device]);
        _queryRepositoryMock.Setup(repository => repository.GetDeviceSharingsForUser(
            userId, It.IsAny<List<Guid>>(), It.IsAny<CancellationToken>())).ReturnsAsync([]);
        SetupInterpreter();

        var result = await _handler.Handle(new DisplayDevicesV2Query { UserId = userId }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var item = Assert.Single(result.Data.Items);
        Assert.False(item.IsOwner);
        Assert.True(item.CanAct);
        Assert.True(item.CanManage);
    }

    [Fact]
    public async Task Handle_DeviceSharingsPermissionsMatrix_EvaluatesCorrectly()
    {
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var displayOverrideDevice = CreateDevice(homeId, Guid.NewGuid());
        var actionOverrideDevice = CreateDevice(homeId, Guid.NewGuid());
        var manageOverrideDevice = CreateDevice(homeId, Guid.NewGuid());

        // Home gives CanManage = true, but device sharing overrides should take precedence
        SetupAccessibleHomes([new AccessibleHome { Id = homeId, Name = "Shared home", IsOwner = false, CanManage = true }]);
        _queryRepositoryMock.Setup(repository => repository.CountDevicesForHomesV2(
            It.IsAny<IReadOnlyCollection<Guid>>(), null, It.IsAny<CancellationToken>())).ReturnsAsync(3);
        _queryRepositoryMock.Setup(repository => repository.GetDevicesV2(
            It.IsAny<IReadOnlyCollection<Guid>>(), null, 1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync([displayOverrideDevice, actionOverrideDevice, manageOverrideDevice]);
        _queryRepositoryMock.Setup(repository => repository.GetDeviceSharingsForUser(
            userId, It.IsAny<List<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Dictionary<Guid, DeviceSharingType>
            {
                [displayOverrideDevice.Id] = DeviceSharingType.Display,
                [actionOverrideDevice.Id] = DeviceSharingType.Action,
                [manageOverrideDevice.Id] = DeviceSharingType.Manage
            });
        SetupInterpreter();

        var result = await _handler.Handle(new DisplayDevicesV2Query { UserId = userId }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var displayItem = result.Data.Items.Single(item => item.Id == displayOverrideDevice.Id);
        Assert.False(displayItem.CanAct);
        Assert.False(displayItem.CanManage);
        Assert.False(displayItem.IsOwner);

        var actionItem = result.Data.Items.Single(item => item.Id == actionOverrideDevice.Id);
        Assert.True(actionItem.CanAct);
        Assert.False(actionItem.CanManage);
        Assert.False(actionItem.IsOwner);

        var manageItem = result.Data.Items.Single(item => item.Id == manageOverrideDevice.Id);
        Assert.True(manageItem.CanAct);
        Assert.True(manageItem.CanManage);
        Assert.False(manageItem.IsOwner);
    }

    [Fact]
    public async Task Handle_MultipleDevices_ExecutesSingleBatchQueriesWithoutPerDeviceHomeCalls()
    {
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var devices = Enumerable.Range(0, 10).Select(_ => CreateDevice(homeId, Guid.NewGuid())).ToList();

        SetupAccessibleHomes([new AccessibleHome { Id = homeId, Name = "Batch Home", IsOwner = false, CanManage = false }]);
        _queryRepositoryMock.Setup(repository => repository.CountDevicesForHomesV2(
            It.IsAny<IReadOnlyCollection<Guid>>(), null, It.IsAny<CancellationToken>())).ReturnsAsync(10);
        _queryRepositoryMock.Setup(repository => repository.GetDevicesV2(
            It.IsAny<IReadOnlyCollection<Guid>>(), null, 1, 10, It.IsAny<CancellationToken>())).ReturnsAsync(devices);
        _queryRepositoryMock.Setup(repository => repository.GetDeviceSharingsForUser(
            userId, It.IsAny<List<Guid>>(), It.IsAny<CancellationToken>())).ReturnsAsync([]);
        SetupInterpreter();

        var result = await _handler.Handle(new DisplayDevicesV2Query { UserId = userId }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(10, result.Data.Items.Count);

        // Verify batch calls: 1 accessible homes call, 1 count call, 1 get devices call, 1 sharings call
        _accessibleHomesClientMock.Verify(client => client.GetResponse<AccessibleHomesResponse>(
            It.IsAny<AccessibleHomesRequest>(), It.IsAny<CancellationToken>(), default), Times.Once);
        _queryRepositoryMock.Verify(repo => repo.CountDevicesForHomesV2(
            It.IsAny<IReadOnlyCollection<Guid>>(), null, It.IsAny<CancellationToken>()), Times.Once);
        _queryRepositoryMock.Verify(repo => repo.GetDevicesV2(
            It.IsAny<IReadOnlyCollection<Guid>>(), null, 1, 10, It.IsAny<CancellationToken>()), Times.Once);
        _queryRepositoryMock.Verify(repo => repo.GetDeviceSharingsForUser(
            userId, It.Is<List<Guid>>(ids => ids.Count == 10), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenDeviceInterpretationFails_ReturnsFailure()
    {
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var device = CreateDevice(homeId, userId);

        SetupAccessibleHomes([new AccessibleHome { Id = homeId, Name = "Owned home", IsOwner = true, CanManage = true }]);
        _queryRepositoryMock.Setup(repository => repository.CountDevicesForHomesV2(
            It.IsAny<IReadOnlyCollection<Guid>>(), null, It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _queryRepositoryMock.Setup(repository => repository.GetDevicesV2(
            It.IsAny<IReadOnlyCollection<Guid>>(), null, 1, 10, It.IsAny<CancellationToken>())).ReturnsAsync([device]);
        _queryRepositoryMock.Setup(repository => repository.GetDeviceSharingsForUser(
            userId, It.IsAny<List<Guid>>(), It.IsAny<CancellationToken>())).ReturnsAsync([]);

        _interpreterMock.Setup(interpreter => interpreter.Interpret(It.IsAny<Device>()))
            .ReturnsAsync(Result<DisplayDeviceModel>.Failure(Error.Failure("InterpretationError", "Failed to interpret device tile.")));

        var result = await _handler.Handle(new DisplayDevicesV2Query { UserId = userId }, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("InterpretationError", result.Errors.First().Code);
    }

    [Fact]
    public async Task Handle_PageOutOfBounds_ReturnsEmptyItemsAndPreservesTotalCount()
    {
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();

        SetupAccessibleHomes([new AccessibleHome { Id = homeId, Name = "Owned home", IsOwner = true, CanManage = true }]);
        _queryRepositoryMock.Setup(repository => repository.CountDevicesForHomesV2(
            It.IsAny<IReadOnlyCollection<Guid>>(), null, It.IsAny<CancellationToken>())).ReturnsAsync(5);
        _queryRepositoryMock.Setup(repository => repository.GetDevicesV2(
            It.IsAny<IReadOnlyCollection<Guid>>(), null, 99, 10, It.IsAny<CancellationToken>())).ReturnsAsync([]);

        var result = await _handler.Handle(new DisplayDevicesV2Query
        {
            UserId = userId,
            Page = 99,
            Size = 10
        }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Data.Items);
        Assert.Equal(99, result.Data.Page);
        Assert.Equal(10, result.Data.PageSize);
        Assert.Equal(5, result.Data.TotalCount);
        Assert.True(result.Data.CanCreate);
    }

    [Fact]
    public async Task Handle_DeviceWithoutAccessibleHomeReference_ReturnsFailure()
    {
        var userId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var otherHomeId = Guid.NewGuid();
        var deviceWithOtherHome = CreateDevice(otherHomeId, userId);

        SetupAccessibleHomes([new AccessibleHome { Id = homeId, Name = "Owned home", IsOwner = true, CanManage = true }]);
        _queryRepositoryMock.Setup(repository => repository.CountDevicesForHomesV2(
            It.IsAny<IReadOnlyCollection<Guid>>(), null, It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _queryRepositoryMock.Setup(repository => repository.GetDevicesV2(
            It.IsAny<IReadOnlyCollection<Guid>>(), null, 1, 10, It.IsAny<CancellationToken>())).ReturnsAsync([deviceWithOtherHome]);
        _queryRepositoryMock.Setup(repository => repository.GetDeviceSharingsForUser(
            userId, It.IsAny<List<Guid>>(), It.IsAny<CancellationToken>())).ReturnsAsync([]);

        var result = await _handler.Handle(new DisplayDevicesV2Query { UserId = userId }, CancellationToken.None);

        Assert.True(result.IsFailure);
    }

    private void SetupAccessibleHomes(IReadOnlyCollection<AccessibleHome> homes)
    {
        var response = new Mock<Response<AccessibleHomesResponse>>();
        response.Setup(item => item.Message).Returns(new AccessibleHomesResponse { Items = homes });
        _accessibleHomesClientMock.Setup(client => client.GetResponse<AccessibleHomesResponse>(
            It.IsAny<AccessibleHomesRequest>(), It.IsAny<CancellationToken>(), default)).ReturnsAsync(response.Object);
    }

    private void SetupInterpreter()
    {
        _interpreterMock.Setup(interpreter => interpreter.Interpret(It.IsAny<Device>()))
            .ReturnsAsync((Device device) => Result<DisplayDeviceModel>.Success(new DisplayDeviceModel
            {
                Id = device.Id,
                Name = device.Name,
                Tile = new DisplayDeviceTileModel { Type = DeviceTileType.Default },
                Presence = new DisplayPresenceModel { Type = DevicePresenceType.Default }
            }));
    }

    private static Device CreateDevice(Guid homeId, Guid ownerId) => new()
    {
        Id = Guid.NewGuid(),
        Name = $"Device {Guid.NewGuid():N}",
        HomeReference = new HomeReference { HomeId = homeId, OwnerId = ownerId }
    };
}
