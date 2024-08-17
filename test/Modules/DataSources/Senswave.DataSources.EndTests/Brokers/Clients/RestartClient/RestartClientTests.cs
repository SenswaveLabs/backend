using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.Integration.DataSource.BrokerConnection.Restart;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Net;
using Xunit;

namespace Senswave.DataSources.EndTests.Brokers.Clients.RestartClient;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class RestartClientTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var brokerId = await PostBroker();
        var response = await client.PatchAsync($"{_baseClientsPath}/{brokerId}/restart", null);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task FailsToRestartNotWorkingClient()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var brokerId = await PostBroker();
        await AuthorizeClientAsUser(client);

        var stopResponse = await client.PatchAsync($"{_baseClientsPath}/{brokerId}/restart", null);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, stopResponse.StatusCode);
    }

    [Fact]
    public async Task NotOwnerCanRestartConnection()
    {
        // Arrange
        var client = CreateClient();
        var clientService = Services.GetRequiredService<IClientService>();
        var testHarness = Services.GetRequiredService<ITestHarness>()!;

        // Act
        var brokerId = await PostBroker();
        await AuthorizeClientAsAdmin(client);

        await testHarness.Start();
        var restartResponse = await client.PatchAsync($"{_baseClientsPath}/{brokerId}/restart", null);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, restartResponse.StatusCode);
        Assert.False(await testHarness.Published.Any<RestartClientRequest>());
    }
}
