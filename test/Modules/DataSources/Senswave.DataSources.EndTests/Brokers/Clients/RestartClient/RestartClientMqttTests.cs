using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.Integration.DataSource.BrokerConnection.Restart;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using System.Net;
using Xunit;

namespace Senswave.DataSources.EndTests.Brokers.Clients.RestartClient;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class RestartClientMqttTests(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    [Fact]
    public async Task OwnerCanRestartConnection()
    {
        // Arrange
        var client = CreateClient();
        var clientService = Services.GetRequiredService<IClientService>();
        var testHarness = Services.GetRequiredService<ITestHarness>()!;

        // Act
        var brokerId = await PostMqttBroker();
        await AuthorizeClientAsUser(client);
        await StartBrokerClient(brokerId);

        var clientResult = clientService.GetClient(brokerId);
        var connected = clientResult.Data.IsConnected;
        var stopResult = await clientResult.Data.Stop();
        var disconnected = clientResult.Data.IsConnected;

        await testHarness.Start();
        var restartResponse = await client.PatchAsync($"{_baseClientsPath}/{brokerId}/restart", null);
        var currentClient = clientService.GetClient(brokerId);

        // Assert
        Assert.True(clientResult.IsSuccess);
        Assert.True(connected);
        Assert.True(stopResult.IsSuccess);
        Assert.False(disconnected);
        Assert.Equal(HttpStatusCode.NoContent, restartResponse.StatusCode);
        Assert.True(currentClient.IsSuccess);
        Assert.True(currentClient.Data.IsConnected);
        Assert.True(await testHarness.Published.Any<RestartClientRequest>());

        StopBrokerClientInternal(brokerId);
    }

    [Fact]
    public async Task NotOwnerCanRestartConnection()
    {
        // Arrange
        var client = CreateClient();
        var clientService = Services.GetRequiredService<IClientService>();
        var testHarness = Services.GetRequiredService<ITestHarness>()!;

        // Act
        var brokerId = await PostMqttBroker();
        await AuthorizeClientAsAdmin(client);
        await StartBrokerClient(brokerId);

        var clientResult = clientService.GetClient(brokerId);
        var connected = clientResult.Data.IsConnected;
        var stopResult = await clientResult.Data.Stop();
        var disconnected = clientResult.Data.IsConnected;

        await testHarness.Start();
        var restartResponse = await client.PatchAsync($"{_baseClientsPath}/{brokerId}/restart", null);
        var currentClient = clientService.GetClient(brokerId);

        // Assert
        Assert.True(clientResult.IsSuccess);
        Assert.True(connected);
        Assert.True(stopResult.IsSuccess);
        Assert.False(disconnected);
        Assert.Equal(HttpStatusCode.NotFound, restartResponse.StatusCode);
        Assert.True(currentClient.IsSuccess);
        Assert.False(currentClient.Data.IsConnected);
        Assert.False(await testHarness.Published.Any<RestartClientRequest>());

        StopBrokerClientInternal(brokerId);
    }
}
