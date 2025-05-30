using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using System.Text.Json.Nodes;

namespace Senswave.Devices.EndTests.Mqtt.Widgets.Types;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class RadioActionMqttTests(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    [Fact]
    public async Task RadioOperationsWorks()
    {
        // Arrange
        var user = await CreateUser();
        var (broker, _, device) = await Arrange();
        var operation = await PostOptionsOperation(device);
        var widget = await PostRadioWidget(operation);

        var clients = Services.GetRequiredService<IClientService>();
        await StartBrokerClient(broker);
        var connection = clients.GetClient(broker);
        var value = new JsonObject
        {
            ["value"] = "Option1"
        };

        // Act
        var response = await user.PostAsync($"{Paths.WidgetsPath}/{widget}/action", value.Serialize());

        // Assert
        Assert.True(connection.IsSuccess);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        //Cleanup
        await StopBrokerClientInternal(broker);
    }

    [Fact]
    public async Task InvalidOperationOption()
    {
        // Arrange
        var user = await CreateUser();
        var (broker, _, device) = await Arrange();
        var operation = await PostOptionsOperation(device);
        var widget = await PostRadioWidget(operation);

        var clients = Services.GetRequiredService<IClientService>();
        await StartBrokerClient(broker);
        var connection = clients.GetClient(broker);
        var value = new JsonObject
        {
            ["value"] = "Option1123"
        };

        // Act
        var response = await user.PostAsync($"{Paths.WidgetsPath}/{widget}/action", value.Serialize());

        // Assert
        Assert.True(connection.IsSuccess);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        //Cleanup
        await StopBrokerClientInternal(broker);
    }

    private async Task<(Guid, Guid, Guid)> Arrange()
    {
        var broker = await PostMqttBroker();
        var home = await PostAndPutBrokerForHome(broker);
        var deviceId = await PostDevice(home);

        return (broker, home, deviceId);
    }
}
