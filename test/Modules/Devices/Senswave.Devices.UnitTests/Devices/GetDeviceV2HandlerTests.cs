using MassTransit;
using Senswave.Abstractions.Resulting;
using Senswave.Devices.Application.Devices.Features.GetDeviceV2;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Integration.Homes.AccessibleHomes;

namespace Senswave.Devices.UnitTests.Devices;

[Trait("Collection", "UnitTests")]
public sealed class GetDeviceV2HandlerTests
{
    private readonly Mock<IDeviceAccessService> accessService = new();
    private readonly Mock<IDeviceQueryRepository> repository = new();
    private readonly Mock<IRequestClient<AccessibleHomesRequest>> accessibleHomesClient = new();
    private readonly GetDeviceV2Handler handler;

    public GetDeviceV2HandlerTests()
    {
        handler = new GetDeviceV2Handler(
            accessService.Object,
            repository.Object,
            accessibleHomesClient.Object,
            Mock.Of<ILogger<GetDeviceV2Handler>>());
    }

    [Fact]
    public async Task Handle_UserCannotDisplayDevice_ReturnsFailure()
    {
        var userId = Guid.NewGuid();
        var deviceId = Guid.NewGuid();
        accessService.Setup(item => item.CanDisplay(userId, deviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure(Error.Failure("NoAccess", "Access denied")));

        var result = await handler.Handle(
            new GetDeviceV2Query { UserId = userId, DeviceId = deviceId },
            CancellationToken.None);

        Assert.True(result.IsFailure);
        repository.Verify(item => item.GetDeviceSummary(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_DeviceNotFound_ReturnsFailure()
    {
        var userId = Guid.NewGuid();
        var deviceId = Guid.NewGuid();
        accessService.Setup(item => item.CanDisplay(userId, deviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());
        repository.Setup(item => item.GetDeviceSummary(deviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DeviceSummary?)null);

        var result = await handler.Handle(
            new GetDeviceV2Query { UserId = userId, DeviceId = deviceId },
            CancellationToken.None);

        Assert.True(result.IsFailure);
    }

    [Fact]
    public async Task Handle_ValidDeviceMapsHomeRoomAndPermissionsWithoutLoadingAggregate()
    {
        var userId = Guid.NewGuid();
        var deviceId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var device = CreateDevice(deviceId, homeId, userId, roomId);

        SetupSuccessfulAccess(userId, deviceId, isOwner: true, canAct: true, canManage: true);
        repository.Setup(item => item.GetDeviceSummary(deviceId, It.IsAny<CancellationToken>())).ReturnsAsync(device);
        SetupAccessibleHomes([new AccessibleHome
        {
            Id = homeId,
            Name = "Home",
            Icon = "home",
            IsOwner = true,
            CanManage = true,
            Rooms = [new AccessibleRoom { Id = roomId, Name = "Office" }]
        }]);

        var result = await handler.Handle(
            new GetDeviceV2Query { UserId = userId, DeviceId = deviceId },
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(deviceId, result.Data.Id);
        Assert.Equal("Home", result.Data.Home.Name);
        Assert.Equal("home", result.Data.Home.Icon);
        Assert.True(result.Data.Home.IsOwner);
        Assert.True(result.Data.Home.CanManage);
        Assert.NotNull(result.Data.Room);
        Assert.Equal("Office", result.Data.Room.Name);
        Assert.True(result.Data.IsOwner);
        Assert.True(result.Data.CanAct);
        Assert.True(result.Data.CanManage);
        repository.Verify(item => item.GetDevice(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_UnassignedDeviceReturnsNullRoom()
    {
        var userId = Guid.NewGuid();
        var deviceId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        SetupSuccessfulAccess(userId, deviceId, isOwner: false, canAct: false, canManage: false);
        repository.Setup(item => item.GetDeviceSummary(deviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDevice(deviceId, homeId, Guid.NewGuid()));
        SetupAccessibleHomes([new AccessibleHome { Id = homeId, Name = "Shared", CanManage = false }]);

        var result = await handler.Handle(
            new GetDeviceV2Query { UserId = userId, DeviceId = deviceId },
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Null(result.Data.Room);
        Assert.False(result.Data.IsOwner);
        Assert.False(result.Data.CanAct);
        Assert.False(result.Data.CanManage);
    }

    private void SetupSuccessfulAccess(Guid userId, Guid deviceId, bool isOwner, bool canAct, bool canManage)
    {
        accessService.Setup(item => item.CanDisplay(userId, deviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());
        accessService.Setup(item => item.IsOwner(userId, deviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(isOwner ? Result.Success() : Result.Failure(Error.Failure("NotOwner", "Not owner")));
        accessService.Setup(item => item.CanAct(userId, deviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(canAct ? Result.Success() : Result.Failure(Error.Failure("CannotAct", "Cannot act")));
        accessService.Setup(item => item.CanManage(userId, deviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(canManage ? Result.Success() : Result.Failure(Error.Failure("CannotManage", "Cannot manage")));
    }

    private void SetupAccessibleHomes(IReadOnlyCollection<AccessibleHome> homes)
    {
        var response = new Mock<Response<AccessibleHomesResponse>>();
        response.Setup(item => item.Message).Returns(new AccessibleHomesResponse { Items = homes });
        accessibleHomesClient.Setup(client => client.GetResponse<AccessibleHomesResponse>(
            It.IsAny<AccessibleHomesRequest>(), It.IsAny<CancellationToken>(), default)).ReturnsAsync(response.Object);
    }

    private static DeviceSummary CreateDevice(Guid deviceId, Guid homeId, Guid ownerId, Guid? roomId = null) => new()
    {
        Id = deviceId,
        HomeId = homeId,
        HomeOwnerId = ownerId,
        RoomId = roomId,
        Name = "Test Device",
        Icon = "lightbulb",
        CreatedAtUtc = DateTime.UtcNow,
        UpdatedAtUtc = DateTime.UtcNow
    };
}
