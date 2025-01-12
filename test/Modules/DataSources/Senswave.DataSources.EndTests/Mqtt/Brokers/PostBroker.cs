using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Net;
using Xunit;

namespace Senswave.DataSources.EndTests.Mqtt.Brokers;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class PostBroker(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    [Fact]
    public async Task UserCanCreateBroker()
    {
        // Arrange
        var client = CreateClient();
        var request = new PostBrokerRequest()
        {
            Name = Guid.NewGuid().ToString(),
            ClientName = Guid.NewGuid().ToString(),

            Url = Factory.GetMqttProvider().Hostname,
            Port = Factory.GetMqttProvider().Port,
            ProtocolVersion = Factory.GetMqttProvider().Version,
            UseTls = Factory.GetMqttProvider().UseTls,

            Password = Factory.GetMqttProvider().Password,
            Username = Factory.GetMqttProvider().Username
        }.Serialize();

        // Act
        await DeleteBroker();
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.BrokersPath, request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task InvalidPasswordForBrokerIsNotCreatingBroker()
    {
        // Arrange
        var client = CreateClient();
        var request = new PostBrokerRequest()
        {
            Name = Guid.NewGuid().ToString(),
            ClientName = Guid.NewGuid().ToString(),

            Url = Factory.GetMqttProvider().Hostname,
            Port = Factory.GetMqttProvider().Port,
            ProtocolVersion = Factory.GetMqttProvider().Version,
            UseTls = Factory.GetMqttProvider().UseTls,

            Password = Factory.GetMqttProvider().Password + Factory.GetMqttProvider().Password,
            Username = Factory.GetMqttProvider().Username
        }.Serialize();

        // Act
        await DeleteBroker();
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.BrokersPath, request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
