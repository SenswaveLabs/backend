using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.Integration.DataSource.BrokerConnection.Stop;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Net;
using Xunit;

namespace Senswave.DataSources.EndTests.Brokers.Clients.StopClient;

[Collection("Mqtt E2E Tests Collection")]
public class StopClientMqttTests(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    [Fact]
    public async Task OwnerCanStopConnection()
    {
        // Arrange
        var client = CreateClient();
        var startRequest = new StartClientRequest()
        {
            Password = Factory.MqttPassword,
            Username = Factory.MqttUsername
        }.Serialize();

        var clientService = Services.GetRequiredService<IClientService>();
        var testHarness = Services.GetRequiredService<ITestHarness>()!;

        // Act
        var brokerId = await PostMqttBroker();
        await AuthorizeClientAsUser(client);

        await StartBrokerClient(brokerId);

        await testHarness.Start();
        var stopResponse = await client.DeleteAsync($"{_baseClientsPath}/{brokerId}");

        var currentClient = clientService.GetClient(brokerId);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, stopResponse.StatusCode);
        Assert.True(currentClient.IsFailure);
        Assert.True(await testHarness.Published.Any<StopClientRequest>());
    }

    [Fact]
    public async Task NotOwnerCannotStopClient()
    {
        // Arrange
        var client = CreateClient();
        var startRequest = new StartClientRequest()
        {
            Password = Factory.MqttPassword,
            Username = Factory.MqttUsername
        }.Serialize();

        var clientService = Services.GetRequiredService<IClientService>();
        var testHarness = Services.GetRequiredService<ITestHarness>()!;

        // Act
        var brokerId = await PostMqttBroker();
        await AuthorizeClientAsAdmin(client);

        await StartBrokerClient(brokerId);

        await testHarness.Start();
        var stopResponse = await client.DeleteAsync($"{_baseClientsPath}/{brokerId}");

        var currentClient = clientService.GetClient(brokerId);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, stopResponse.StatusCode);
        Assert.True(currentClient.IsSuccess);
        Assert.True(await testHarness.Published.Any<StopClientRequest>());

        StopBrokerClientInternal(brokerId);
    }
}
