using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.EndTests.Models;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.Devices.EndTests.Base.Devices;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class PatchDeviceTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var admin = CreateClient();
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var room = await PostRoom(home);
        var device = await PostDevice(home);

        var request = ToRequest(home, room);

        // Act
        var response = await admin.PatchAsync($"{Paths.DevicesPath}/{device}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ValidationWorking()
    {
        var user = CreateClient();
        await AuthorizeClientAsUser(user);

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var room = await PostRoom(home);
        var device = await PostDevice(home);

        var tooLongNameRequest = ToRequest(home, room);
        tooLongNameRequest.Name = new string('a', 65);

        var tooLongIcon = ToRequest(home, room);
        tooLongIcon.Icon = new string('a', 129);

        // Act
        var response1 = await user.PatchAsync($"{Paths.DevicesPath}/{device}", tooLongNameRequest.Serialize());
        var response2 = await user.PatchAsync($"{Paths.DevicesPath}/{device}", tooLongIcon.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response1.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, response2.StatusCode);
    }

    [Fact]
    public async Task DeviceShouldBelongToUser()
    {
        // Arrange
        var admin = CreateClient();
        await AuthorizeClientAsAdmin(admin);

        var userHome = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, userHome);
        var userRoom = await PostRoom(userHome);
        var userDevice = await PostDevice(userHome);

        var request = ToRequest(userHome, userRoom);

        // Act
        var response = await admin.PatchAsync($"{Paths.DevicesPath}/{userDevice}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UserCanPatchDevice()
    {
        var user = CreateClient();
        await AuthorizeClientAsUser(user);

        var userHome = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, userHome);
        var userRoom = await PostRoom(userHome);
        var userDevice = await PostDevice(userHome);

        var request = ToRequest(userHome, userRoom);

        // Act
        var response = await user.PatchAsync($"{Paths.DevicesPath}/{userDevice}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task RoomShouldBeInHome()
    {
        var user = CreateClient();
        await AuthorizeClientAsUser(user);

        var userHome = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, userHome);
        var anotherUserHome = await PostHome();

        var userRoom = await PostRoom(anotherUserHome);
        var userDevice = await PostDevice(userHome);

        var request = ToRequest(userHome, userRoom);

        // Act
        var response = await user.PatchAsync($"{Paths.DevicesPath}/{userDevice}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CanChangeDeviceTile()
    {
        var user = CreateClient();
        await AuthorizeClientAsUser(user);

        var userHome = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, userHome);
        var userRoom = await PostRoom(userHome);
        var deviceId = await PostDevice(userHome);
        var operation = await PostBooleanOperation(deviceId);

        var request = ToRequest(userHome, userRoom);
        request.Name = "TestName1234";
        request.Type = "Switch";
        request.OperationId = operation;
        request.Configuration = "{}";

        var scope = Factory.Server.Services.CreateScope();
        var devicesContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();

        // Act
        var response = await user.PatchAsync($"{Paths.DevicesPath}/{deviceId}", request.Serialize());
        var device = await devicesContext.Devices
            .Include(x => x.Tile)
            .FirstAsync(x => x.Id == deviceId);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        Assert.Equal(request.Name, device.Name);
        Assert.Equal(DeviceTileType.Switch, device.Tile.Type);
        Assert.Equal(operation, device.Tile.OperationId);
    }

    [Fact]
    public async Task ValidatesDeviceTile()
    {
        var user = CreateClient();
        await AuthorizeClientAsUser(user);

        var userHome = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, userHome);
        var userRoom = await PostRoom(userHome);
        var deviceId = await PostDevice(userHome);
        var operation = await PostBooleanOperation(deviceId);

        var request = ToRequest(userHome, userRoom);
        request.Type = "Switches";
        request.OperationId = operation;
        request.Configuration = "{}";

        var scope = Factory.Server.Services.CreateScope();
        var devicesContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();

        // Act
        var response = await user.PatchAsync($"{Paths.DevicesPath}/{deviceId}", request.Serialize());
        response = await user.PatchAsync($"{Paths.DevicesPath}/{deviceId}", request.Serialize());
        var device = await devicesContext.Devices
            .Include(x => x.Tile)
            .FirstAsync(x => x.Id == deviceId);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(DeviceTileType.None, device.Tile.Type);
    }

    [Fact]
    public async Task CanRevokeDeviceTile()
    {
        var user = CreateClient();
        await AuthorizeClientAsUser(user);

        var userHome = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, userHome);
        var userRoom = await PostRoom(userHome);
        var userDevice = await PostDevice(userHome);
        var operation = await PostBooleanOperation(userDevice);

        var request = ToRequest(userHome, userRoom);
        request.Type = "Switch";
        request.OperationId = operation;
        request.Configuration = "{}";

        var scope = Factory.Server.Services.CreateScope();
        var devicesContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();

        // Act
        var response = await user.PatchAsync($"{Paths.DevicesPath}/{userDevice}", request.Serialize());

        request.Type = "None";
        request.OperationId = Guid.Empty;
        request.Configuration = "{}";
        var response2 = await user.PatchAsync($"{Paths.DevicesPath}/{userDevice}", request.Serialize());

        var device = await devicesContext.Devices
            .Include(x => x.Tile)
            .FirstAsync(x => x.Id == userDevice);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, response2.StatusCode);

        Assert.Equal(DeviceTileType.None, device.Tile.Type);
        Assert.Null(device.Tile.OperationId);
    }

    [Fact]
    public async Task UserWithProperHomePrivilegeCanPatchDevice()
    {
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);

        var userHome = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, userHome);
        var userRoom = await PostRoom(userHome);
        var userDevice = await PostDevice(userHome);

        var request = ToRequest(userHome, userRoom);
        await PrepareHomeSharingForAdmin(userHome);

        // Act
        var response = await friend.PatchAsync($"{Paths.DevicesPath}/{userDevice}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(ManageDevicePrivileges))]
    public async Task UserWithProperPrivilegeCanPatchDevice(string privilege)
    {
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);

        var userHome = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, userHome);
        var userRoom = await PostRoom(userHome);
        var userDevice = await PostDevice(userHome);

        var request = ToRequest(userHome, userRoom);
        await PrepareHomeSharingForAdmin(userHome);
        await PrepareDeviceSharing(privilege, userDevice);

        // Act
        var response = await friend.PatchAsync($"{Paths.DevicesPath}/{userDevice}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Theory]
    [InlineData(_displayPrivilege)]
    [InlineData(_actionPrivilege)]
    public async Task UserWithNonProperPrivilegeCanNotPatchDevice(string privilege)
    {
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var userRoom = await PostRoom(home);
        var userDevice = await PostDevice(home);

        var request = ToRequest(home, userRoom);
        await PrepareHomeSharingForAdmin(home);
        await PrepareDeviceSharing(privilege, userDevice);

        // Act
        var response = await friend.PatchAsync($"{Paths.DevicesPath}/{userDevice}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UserWithNonProperHomePrivilegeCanNotPatchDevice()
    {
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var userRoom = await PostRoom(home);
        var userDevice = await PostDevice(home);

        var request = ToRequest(home, userRoom);
        await PrepareHomeSharingForAdmin(home, _displayPrivilege);

        // Act
        var response = await friend.PatchAsync($"{Paths.DevicesPath}/{userDevice}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static PatchDeviceTestDto ToRequest(Guid homeId, Guid roomId) => new()
    {
        RoomId = roomId,
        Name = string.Concat("Device", Guid.NewGuid().ToString().AsSpan(1, 20)),
        Icon = string.Concat("Icon", Guid.NewGuid().ToString().AsSpan(1, 10))
    };
}