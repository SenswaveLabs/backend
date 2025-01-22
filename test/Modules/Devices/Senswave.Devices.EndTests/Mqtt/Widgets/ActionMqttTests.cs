//using Microsoft.Extensions.DependencyInjection;
//using Senswave.DataSources.BrokerConnection.Services;
//using Senswave.Devices.EndTests.Models;
//using Senswave.TestInfrastructure.Extensions;
//using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
//using System.Text.Json.Nodes;

//namespace Senswave.Devices.EndTests.Mqtt.Widgets;

//[Collection("Mqtt E2E Tests Collection")]
//[Trait("Collection", "MqttEndTest")]
//public class ActionMqttTests(MqttTestEnvironment factory) : MqttFeatureTest(factory)
//{
//    public static List<object[]> CanActPriviliges => DevicePrivilegeList
//            .Where(privilege => !privilege.Contains(_displayPrivilege))
//            .ToList();

//    [Fact]
//    public async Task OwnerCanInvokeAction()
//    {
//        // Arrange
//        var client = CreateClient();
//        var broker = await PostMqttBroker();
//        var home = await PostAndPutBrokerForHome(broker);
//        var deviceId = await PostDevice(home);
//        var operationId = await PostBooleanOperation(deviceId);
//        var dashboard = await PostDashboard(deviceId);
//        var widgetId = await PostSwitchWidget(operationId, dashboard);

//        var clients = Services.GetRequiredService<IClientService>();

//        var action = new ActionRequest
//        {
//            Value = "true"
//        }.Serialize();


//        await StartBrokerClient(broker);
//        var connection = clients.GetClient(broker);

//        // Act
//        await AuthorizeClientAsUser(client);
//        var response = await client.PostAsync($"{Paths.WidgetsPath}/{widgetId}/action", action);

//        // Assert
//        Assert.True(connection.IsSuccess);
//        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

//        //Cleanup
//        await StopBrokerClientInternal(broker);
//    }

//    [Fact]
//    public async Task InterpretationResultReturnedOnSuccess()
//    {
//        // Arrange
//        var client = CreateClient();
//        var broker = await PostMqttBroker();
//        var home = await PostAndPutBrokerForHome(broker);
//        var deviceId = await PostDevice(home);
//        var operationId = await PostBooleanOperation(deviceId);
//        var dashboard = await PostDashboard(deviceId);
//        var widgetId = await PostSwitchWidget(operationId, dashboard);

//        var clients = Services.GetRequiredService<IClientService>();

//        var action = new ActionRequest
//        {
//            Value = "true"
//        }.Serialize();


//        await StartBrokerClient(broker);
//        var connection = clients.GetClient(broker);

//        // Act
//        await AuthorizeClientAsUser(client);
//        var response = await client.PostAsync($"{Paths.WidgetsPath}/{widgetId}/action", action);
//        var responseContent = await response.Content.ReadAsStringAsync();
//        var widget = JsonNode.Parse(responseContent)!.AsObject();

//        // Assert
//        Assert.True(connection.IsSuccess);
//        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
//        Assert.Equal(widgetId.ToString(), widget["id"]!.ToString());

//        //Cleanup
//        await StopBrokerClientInternal(broker);
//    }

//    [Theory]
//    [MemberData(nameof(CanActPriviliges))]
//    public async Task FriendCanInvokeAction(string privilege)
//    {
//        // Arrange
//        var client = CreateClient();
//        var broker = await PostMqttBroker();
//        var home = await PostAndPutBrokerForHome(broker);
//        var deviceId = await PostDevice(home);
//        var operationId = await PostBooleanOperation(deviceId);
//        var dashboard = await PostDashboard(deviceId);
//        var widgetId = await PostSwitchWidget(operationId, dashboard);
//        await PrepareHomeSharing(home);
//        await PrepareDeviceSharing(privilege, deviceId);

//        var clients = Services.GetRequiredService<IClientService>();

//        var action = new ActionRequest
//        {
//            Value = "true"
//        }.Serialize();


//        await StartBrokerClient(broker);
//        var connection = clients.GetClient(broker);

//        // Act
//        await AuthorizeClientAsAdmin(client);
//        var response = await client.PostAsync($"{Paths.WidgetsPath}/{widgetId}/action", action);

//        // Assert
//        Assert.True(connection.IsSuccess);
//        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

//        //Cleanup
//        await StopBrokerClientInternal(broker);
//        await RemoveSharings(home);
//    }

//    [Fact]
//    public async Task FriendCanNotInvokeAction()
//    {
//        // Arrange
//        var privilege = "Display";
//        var client = CreateClient();
//        var broker = await PostMqttBroker();
//        var home = await PostAndPutBrokerForHome(broker);
//        var deviceId = await PostDevice(home);
//        var operationId = await PostBooleanOperation(deviceId);
//        var dashboard = await PostDashboard(deviceId);
//        var widgetId = await PostSwitchWidget(operationId, dashboard);

//        await PrepareHomeSharing(home);
//        await PrepareDeviceSharing(privilege, deviceId);

//        var clients = Services.GetRequiredService<IClientService>();

//        var action = new ActionRequest
//        {
//            Value = "true"
//        }.Serialize();


//        await StartBrokerClient(broker);
//        var connection = clients.GetClient(broker);

//        // Act
//        await AuthorizeClientAsAdmin(client);
//        var response = await client.PostAsync($"{Paths.WidgetsPath}/{widgetId}/action", action);

//        // Assert
//        Assert.True(connection.IsSuccess);
//        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

//        //Cleanup
//        await StopBrokerClientInternal(broker);
//    }
//}
