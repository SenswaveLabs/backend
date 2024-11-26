using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Text.Json.Nodes;

namespace Senswave.Devices.EndTests.Widgets.Action;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class ActionMqttTests(MqttTestEnvironment factory) : MqttFeatureTest(factory)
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
        var dashboard = await PostDashboard(deviceId);
        var widgetId = await PostSwitchWidget(operationId, dashboard);

        var clients = Services.GetRequiredService<IClientService>();

        var action = new ActionRequest
        {
            Value = "true"
        }.Serialize();


        await StartBrokerClient(broker);
        var connection = clients.GetClient(broker);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync($"{_baseWidgetsPath}/{widgetId}/action", action);

        // Assert
        Assert.True(connection.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        //Cleanup
        await StopBrokerClientInternal(broker);
    }

    [Fact]
    public async Task InterpretationResultReturnedOnSuccess()
    {
        // Arrange
        var client = CreateClient();
        var broker = await PostMqttBroker();
        var home = await PostAndPutBrokerForHome(broker);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);
        var dashboard = await PostDashboard(deviceId);
        var widgetId = await PostSwitchWidget(operationId, dashboard);

        var clients = Services.GetRequiredService<IClientService>();

        var action = new ActionRequest
        {
            Value = "true"
        }.Serialize();


        await StartBrokerClient(broker);
        var connection = clients.GetClient(broker);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync($"{_baseWidgetsPath}/{widgetId}/action", action);
        var responseContent = await response.Content.ReadAsStringAsync();
        var widget = JsonNode.Parse(responseContent)!.AsObject();

        // Assert
        Assert.True(connection.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(widgetId.ToString(), widget["id"]!.ToString());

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
        var dashboard = await PostDashboard(deviceId);
        var widgetId = await PostSwitchWidget(operationId, dashboard);

        await PrepareHomeSharing(home);

        var request = PostDeviceSharingsRequest.PrepareRequest(
            new List<Guid> { deviceId },
            new List<string> { privilege });

        await PrepareDeviceSharing(request);

        var clients = Services.GetRequiredService<IClientService>();

        var action = new ActionRequest
        {
            Value = "true"
        }.Serialize();


        await StartBrokerClient(broker);
        var connection = clients.GetClient(broker);

        // Act
        await AuthorizeClientAsAdmin(client);
        var response = await client.PostAsync($"{_baseWidgetsPath}/{widgetId}/action", action);

        // Assert
        Assert.True(connection.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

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
        var dashboard = await PostDashboard(deviceId);
        var widgetId = await PostSwitchWidget(operationId, dashboard);

        await PrepareHomeSharing(home);

        var request = PostDeviceSharingsRequest.PrepareRequest(
            new List<Guid> { deviceId },
            new List<string> { privilege });

        await PrepareDeviceSharing(request);

        var clients = Services.GetRequiredService<IClientService>();

        var action = new ActionRequest
        {
            Value = "true"
        }.Serialize();


        await StartBrokerClient(broker);
        var connection = clients.GetClient(broker);

        // Act
        await AuthorizeClientAsAdmin(client);
        var response = await client.PostAsync($"{_baseWidgetsPath}/{widgetId}/action", action);

        // Assert
        Assert.True(connection.IsSuccess);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        //Cleanup
        await StopBrokerClientInternal(broker);
    }
}
