using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.DevicesTests.TileAction;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class TileActionMqttTests(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    public static List<object[]> CanActPriviliges => DevicePrivilegeList
            .Where(privilege => !privilege.Contains(_getPrivilege))
            .ToList();

    [Fact]
    public async Task OwnerCanInvokeAction()
    {
        // Arrange
        var client = CreateClient();
        var broker = await PostMqttBroker();
        var home = await PostAndPutBrokerForHome(broker);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);
        await PatchDeviceWithSwitchTile(deviceId, operationId);

        var clients = Services.GetRequiredService<IClientService>();

        var tileAction = new TileActionRequest
        {
            Value = "true"
        }.Serialize();


        await StartBrokerClient(broker);
        var connection = clients.GetClient(broker);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync($"{_baseDevicesPath}/{deviceId}/tile/action", tileAction);

        // Assert
        Assert.True(connection.IsSuccess);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        //Cleanup
        await StopBrokerClientInternal(broker);
    }

    [Theory]
    [MemberData(nameof(CanActPriviliges))]
    public async Task FriendCanInvokeAction(string privilege)
    {
        // Arrange
        var client = CreateClient();
        var broker = await PostMqttBroker();
        var home = await PostAndPutBrokerForHome(broker);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);

        await PatchDeviceWithSwitchTile(deviceId, operationId);
        await PrepareHomeSharing(home);

        var request = PostDeviceSharingsRequest.PrepareRequest(
            new List<Guid> { deviceId },
            new List<string> { privilege });

        await PrepareDeviceSharing(request);

        var clients = Services.GetRequiredService<IClientService>();

        var tileAction = new TileActionRequest
        {
            Value = "true"
        }.Serialize();


        await StartBrokerClient(broker);
        var connection = clients.GetClient(broker);

        // Act
        await AuthorizeClientAsAdmin(client);
        var response = await client.PostAsync($"{_baseDevicesPath}/{deviceId}/tile/action", tileAction);

        // Assert
        Assert.True(connection.IsSuccess);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        //Cleanup
        await StopBrokerClientInternal(broker);
    }

    [Fact]
    public async Task FriendCanNotInvokeAction()
    {
        // Arrange
        var privilege = "Get";
        var client = CreateClient();
        var broker = await PostMqttBroker();
        var home = await PostAndPutBrokerForHome(broker);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);

        await PatchDeviceWithSwitchTile(deviceId, operationId);
        await PrepareHomeSharing(home);

        var request = PostDeviceSharingsRequest.PrepareRequest(
            new List<Guid> { deviceId },
            new List<string> { privilege });

        await PrepareDeviceSharing(request);

        var clients = Services.GetRequiredService<IClientService>();

        var tileAction = new TileActionRequest
        {
            Value = "true"
        }.Serialize();


        await StartBrokerClient(broker);
        var connection = clients.GetClient(broker);

        // Act
        await AuthorizeClientAsAdmin(client);
        var response = await client.PostAsync($"{_baseDevicesPath}/{deviceId}/tile/action", tileAction);

        // Assert
        Assert.True(connection.IsSuccess);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        //Cleanup
        await StopBrokerClientInternal(broker);
    }
}
