using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.DataSources.EndTests.Models;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using System.Net;
using Xunit;

namespace Senswave.DataSources.EndTests.Mqtt.Brokers;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class PatchBroker(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    [Fact]
    public async Task PatchBrokerCannotBeInvokedIfWorking()
    {
        // Arrange
        var client = CreateClient();
        var request = new PatchBrokerRequest
        {
            ClientName = "clientName",
            Name = "name",
            Port = 123,
            ProtocolVersion = "MqttV5",
            Url = "url.com"
        }.Serialize();
        var connectionService = Services.GetRequiredService<IClientService>();

        // Act
        var id = await PostMqttBroker();
        await StartBrokerClient(id);

        await AuthorizeClientAsUser(client);

        var firstConnectionResult = connectionService!.GetClient(id);
        var response = await client.PatchAsync($"{Paths.BrokersPath}/{id}", request);
        var secondConnectionResult = connectionService!.GetClient(id);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True(firstConnectionResult.IsSuccess);
        Assert.True(secondConnectionResult.IsSuccess);

        await StopBrokerClientInternal(id);
    }

    [Fact]
    public async Task UserCanPatchHisBrokerWithTest()
    {
        // Arrange
        var client = CreateClient();
        var request = new PatchBrokerRequest
        {
            ClientName = Guid.NewGuid().ToString(),

            Password = Factory.GetMqttProvider().Password,
            Username = Factory.GetMqttProvider().Username
        }.Serialize();

        // Act
        var id = await PostMqttBroker();
        await AuthorizeClientAsUser(client);
        var response = await client.PatchAsync($"{Paths.BrokersPath}/{id}", request);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task UserFailsToPatchBrokerIfTestNotPasses()
    {
        // Arrange
        var client = CreateClient();
        var request = new PatchBrokerRequest
        {
            ClientName = Guid.NewGuid().ToString(),

            Password = Factory.GetMqttProvider().Password + Factory.GetMqttProvider().Password,
            Username = Factory.GetMqttProvider().Username
        }.Serialize();

        // Act
        var id = await PostMqttBroker();
        await AuthorizeClientAsUser(client);
        var response = await client.PatchAsync($"{Paths.BrokersPath}/{id}", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
