using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.Base.Devices;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class PatchDeviceTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var admin = CreateUnauthorizedClient();
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var room = await PostRoom(home);
        var device = await PostDevice(home);

        var request = ToRequest(room);

        // Act
        var response = await admin.PatchAsync($"{Paths.DevicesPath}/{device}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ValidationWorking()
    {
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var room = await PostRoom(home);
        var device = await PostDevice(home);

        var tooLongNameRequest = ToRequest(
            roomId: room, 
            name:new string('a', 65), 
            icon: new string('a', 65));
        
        // Act
        var response = await user.PatchAsync($"{Paths.DevicesPath}/{device}", tooLongNameRequest.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task MalciousDoesNotSeeDevice()
    {
        // Arrange
        var admin = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(admin);

        var userHome = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, userHome);
        var userRoom = await PostRoom(userHome);
        var userDevice = await PostDevice(userHome);

        var request = ToRequest(userRoom);

        // Act
        var response = await admin.PatchAsync($"{Paths.DevicesPath}/{userDevice}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanPatchDevice()
    {
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);

        var userHome = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, userHome);
        var userRoom = await PostRoom(userHome);
        var userDevice = await PostDevice(userHome);

        var request = ToRequest(userRoom);

        // Act
        var response = await user.PatchAsync($"{Paths.DevicesPath}/{userDevice}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task RoomShouldBeInHome()
    {
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);

        var userHome = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, userHome);
        var anotherUserHome = await PostHome();

        var userRoom = await PostRoom(anotherUserHome);
        var userDevice = await PostDevice(userHome);

        var request = ToRequest(userRoom);

        // Act
        var response = await user.PatchAsync($"{Paths.DevicesPath}/{userDevice}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CanAssignDeviceToRoom()
    {
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);

        var home = await PostHome();
        var room = await PostRoom(home);
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var userDevice = await PostDevice(home);

        var request = ToRequest(room);

        // Act
        var patchResponse = await user.PatchAsync($"{Paths.DevicesPath}/{userDevice}", request.Serialize());
        var getResponse = await user.GetAsync($"{Paths.DevicesPath}/{userDevice}");
        var content = await getResponse.Content.ReadAsStringAsync();
        var data = JsonSerializer.Deserialize<JsonObject>(content);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, patchResponse.StatusCode);
        Assert.NotNull(data?["roomId"]);
    }

    [Fact]
    public async Task CanUnAssignDeviceFromRoom()
    {
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);

        var home = await PostHome();
        var room = await PostRoom(home);
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var userDevice = await PostDevice(home);

        var request = ToRequest(room);
        var unassignRequest = RequestFactory.CreatePatchDevice(null);

        // Act
        var patchResponse = await user.PatchAsync($"{Paths.DevicesPath}/{userDevice}", request.Serialize());
        var getResponse = await user.GetAsync($"{Paths.DevicesPath}/{userDevice}");
        var assignContent = await getResponse.Content.ReadAsStringAsync();
        var assignData = JsonSerializer.Deserialize<JsonObject>(assignContent);

        var unassignResponse = await user.PatchAsync($"{Paths.DevicesPath}/{userDevice}", unassignRequest.Serialize());

        var getUnassignResponse = await user.GetAsync($"{Paths.DevicesPath}/{userDevice}");
        var unassignContent = await getUnassignResponse.Content.ReadAsStringAsync();
        var unassignData = JsonSerializer.Deserialize<JsonObject>(unassignContent);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, patchResponse.StatusCode);
        Assert.NotNull(assignData!["roomId"]);
        Assert.Null(unassignData!["roomId"]);
    }

    [Fact]
    public async Task CanChangeDeviceTile()
    {
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);

        var userHome = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, userHome);
        var userRoom = await PostRoom(userHome);
        var deviceId = await PostDevice(userHome);
        var operation = await PostBooleanOperation(deviceId);
        var name = "TestName1234";
        
        var request = ToRequest(
            roomId:userRoom,
            name: name,
            type: "Switch",
            operationId: operation);

        var scope = Factory.Server.Services.CreateScope();
        var devicesContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();

        // Act
        var response = await user.PatchAsync($"{Paths.DevicesPath}/{deviceId}", request.Serialize());
        var device = await devicesContext.Devices
            .Include(x => x.Tile)
            .FirstAsync(x => x.Id == deviceId);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        Assert.Equal(name, device.Name);
        Assert.Equal(DeviceTileType.Switch, device.Tile.Type);
        Assert.Equal(operation, device.Tile.OperationId);
    }

    [Fact]
    public async Task CanChangeOperationForSwitchTile()
    {
        // Arrange 
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);

        var userHome = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, userHome);

        var userRoom = await PostRoom(userHome);
        var deviceId = await PostDevice(userHome);
        var operation = await PostBooleanOperation(deviceId);
        var operation2 = await PostBooleanOperation(deviceId);
        var name = "TestName1234";

        var request = ToRequest(
            roomId: userRoom,
            name: name,
            type: "Switch",
            operationId: operation);

        var request2 = ToRequest(
            type: "Switch",
            operationId: operation2);

        var scope = Factory.Server.Services.CreateScope();
        var devicesContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();

        // Act
        var response = await user.PatchAsync($"{Paths.DevicesPath}/{deviceId}", request.Serialize());
        var response2 = await user.PatchAsync($"{Paths.DevicesPath}/{deviceId}", request2.Serialize());

        var device = await devicesContext.Devices
            .Include(x => x.Tile)
            .FirstAsync(x => x.Id == deviceId);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, response2.StatusCode);
        Assert.Equal(name, device.Name);
        Assert.Equal(DeviceTileType.Switch, device.Tile.Type);
        Assert.Equal(operation2, device.Tile.OperationId);
    }

    [Fact]
    public async Task ValidatesDeviceTile()
    {
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);

        var userHome = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, userHome);
        var userRoom = await PostRoom(userHome);
        var deviceId = await PostDevice(userHome);
        var operation = await PostBooleanOperation(deviceId);

        var request = ToRequest(
            roomId:userRoom,
            type: "Switches",
            operationId: operation);

        var scope = Factory.Server.Services.CreateScope();
        var devicesContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();

        // Act
        var response = await user.PatchAsync($"{Paths.DevicesPath}/{deviceId}", request.Serialize());
        var device = await devicesContext.Devices
            .Include(x => x.Tile)
            .FirstAsync(x => x.Id == deviceId);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(DeviceTileType.Default, device.Tile.Type);
    }

    [Fact]
    public async Task CanRevokeDeviceTile()
    {
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);

        var userHome = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, userHome);
        var userRoom = await PostRoom(userHome);
        var userDevice = await PostDevice(userHome);
        var operation = await PostBooleanOperation(userDevice);

        var request = ToRequest(
            roomId:userRoom,
            type: "Switch",
            operationId: operation);

        var scope = Factory.Server.Services.CreateScope();
        var devicesContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();

        // Act
        var response = await user.PatchAsync($"{Paths.DevicesPath}/{userDevice}", request.Serialize());

        var request2 = ToRequest(
            roomId:userRoom,
            type: "Default");
        
        var response2 = await user.PatchAsync($"{Paths.DevicesPath}/{userDevice}", request2.Serialize());

        var device = await devicesContext.Devices
            .Include(x => x.Tile)
            .FirstAsync(x => x.Id == userDevice);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, response2.StatusCode);

        Assert.Equal(DeviceTileType.Default, device.Tile.Type);
        Assert.Null(device.Tile.OperationId);
    }

    [Theory]
    [MemberData(nameof(ManageDevicePrivileges))]
    public async Task UserWithProperPrivilegeCanPatchDevice(string privilege)
    {
        var friend = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(friend);

        var userHome = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, userHome);
        var userRoom = await PostRoom(userHome);
        var userDevice = await PostDevice(userHome);

        var request = ToRequest(userRoom);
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
        var friend = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(friend);

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var userRoom = await PostRoom(home);
        var userDevice = await PostDevice(home);

        var request = ToRequest(userRoom);
        await PrepareHomeSharingForAdmin(home);
        await PrepareDeviceSharing(privilege, userDevice);

        // Act
        var response = await friend.PatchAsync($"{Paths.DevicesPath}/{userDevice}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UserWithProperHomePrivilegeCanPatchDevice()
    {
        var friend = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(friend);

        var userHome = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, userHome);
        var userRoom = await PostRoom(userHome);
        var userDevice = await PostDevice(userHome);

        var request = ToRequest(userRoom);
        await PrepareHomeSharingForAdmin(userHome);

        // Act
        var response = await friend.PatchAsync($"{Paths.DevicesPath}/{userDevice}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task UserWithNonProperHomePrivilegeCanNotPatchDevice()
    {
        var friend = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(friend);

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var userRoom = await PostRoom(home);
        var userDevice = await PostDevice(home);

        var request = ToRequest(userRoom);
        await PrepareHomeSharingForAdmin(home, _displayPrivilege);

        // Act
        var response = await friend.PatchAsync($"{Paths.DevicesPath}/{userDevice}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static JsonObject ToRequest(Guid? roomId = default, string name="", string icon="",
        string type="", Guid operationId=default) => RequestFactory.CreatePatchDevice(
        roomId: roomId,
        name: name,
        icon: icon,
        operationId: operationId,
        type: type);
}