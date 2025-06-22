using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Extensions;
using Senswave.Devices.Domain.Operations.ValueObjects;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using Senswave.TestInfrastructure.TestSetup.Models.Devices;

namespace Senswave.Devices.EndTests.Base.Devices;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class GetDeviceTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();

        // Act
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var response = await client.GetAsync($"{Paths.DevicesPath}/{deviceId}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanGetHisDevice()
    {
        // Arrange
        var admin = CreateUnauthorizedClient();

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);

        await AuthorizeClientAsUser(admin);

        // Act
        var response = await admin.GetAsync($"{Paths.DevicesPath}/{deviceId}");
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
        var admin = CreateUnauthorizedClient();

        // Act
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        await AuthorizeClientAsAdmin(admin);
        var response = await admin.GetAsync($"{Paths.DevicesPath}/{deviceId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UserCanGetDeviceWithSwitchTile()
    {
        // Arrange
        var admin = CreateUnauthorizedClient();

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var room = await PostRoom(home);
        var deviceId = await PostDevice(home, room);
        var operationId = await PostBooleanOperation(deviceId);
        await PatchDeviceWithSwitchTile(deviceId, operationId);
        await AuthorizeClientAsUser(admin);

        // Act
        var response = await admin.GetAsync($"{Paths.DevicesPath}/{deviceId}");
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

    [MemberData(nameof(DisplayDevicePrivileges))]
    [Theory]
    public async Task UserWithProperPrivilegeCanGetDevice(string privilege)
    {
        // Arrange
        var friend = CreateUnauthorizedClient();

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);

        await AuthorizeClientAsUser(friend);
        await PrepareHomeSharingForAdmin(home);
        await PrepareDeviceSharing(privilege, deviceId);

        // Act
        var response = await friend.GetAsync($"{Paths.DevicesPath}/{deviceId}");
        var data = await response.Content.ReadAsStringAsync();
        var deviceResponse = JsonSerializer.Deserialize<GetDeviceResponse>(data)!;

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(deviceId, deviceResponse.Id);
    }
}