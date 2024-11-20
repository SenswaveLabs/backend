using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Extensions;
using Senswave.Devices.Domain.Operations.ValueObjects;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.DevicesTests.GetDevice;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class GetDeviceTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        
        // Act
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var response = await client.GetAsync($"{_baseDevicesPath}/{deviceId}");
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanGetHisDevice()
    {
        // Arrange
        var admin = CreateClient();
        
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        
        await AuthorizeClientAsUser(admin);
        
        // Act
        var response = await admin.GetAsync($"{_baseDevicesPath}/{deviceId}");
        var data = await response.Content.ReadAsStringAsync();
        var deviceResponse = JsonSerializer.Deserialize<GetDeviceResponse>(data)!;

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(deviceId, deviceResponse.Id);
    }

    [Fact]
    public async Task UserCanNotGetNotHisDevice()
    {
        // Arrange
        var admin = CreateClient();

        // Act
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        await AuthorizeClientAsAdmin(admin);
        var response = await admin.GetAsync($"{_baseDevicesPath}/{deviceId}");
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UserCanGetDeviceWithSwitchTile()
    {
        // Arrange
        var admin = CreateClient();

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var room = await PostRoom(home);
        var deviceId = await PostDevice(home, room);
        var operationId = await PostBooleanOperation(deviceId);
        await PatchDeviceWithSwitchTile(deviceId, operationId);
        await AuthorizeClientAsUser(admin);

        // Act
        var response = await admin.GetAsync($"{_baseDevicesPath}/{deviceId}");
        var data = await response.Content.ReadAsStringAsync();
        var deviceResponse = JsonSerializer.Deserialize<GetDeviceResponse>(data)!;

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(data);
        Assert.Equal(deviceId, deviceResponse.Id);
        Assert.Equal(room, deviceResponse.RoomId);
        Assert.Equal(operationId.ToString(), deviceResponse.Tile.OperationId);
        Assert.Equal(DeviceTileType.Switch, deviceResponse.Tile.Type.ToDeviceTileType());
    }

    [MemberData(nameof(GetDevicePrivileges))]
    [Theory]
    public async Task UserWithProperPrivilegeCanGetDevice(string privilege)
    {
        // Arrange
        var friend = CreateClient();
        
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        
        await AuthorizeClientAsUser(friend);
        await PrepareDeviceSharing(PostDeviceSharingsRequest.PrepareRequest(
            new List<Guid> { deviceId }, new List<string> { privilege }));
        
        // Act
        var response = await friend.GetAsync($"{_baseDevicesPath}/{deviceId}");
        var data = await response.Content.ReadAsStringAsync();
        var deviceResponse = JsonSerializer.Deserialize<GetDeviceResponse>(data)!;

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(deviceId, deviceResponse.Id);
    }
}