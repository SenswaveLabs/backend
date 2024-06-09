using Senswave.DataSources.Domain.Connection.Enums;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestFixtures;
using System.Net;
using System.Text.Json;
using Xunit;

namespace Senswave.DataSources.EndTests.ConnectionTests.ConnectionStatus;

[Collection("Base E2E Tests Collection")]
public class ConnectionStatusTests(BaseTestEnvironment apiFactory) : BaseFeatureTest(apiFactory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var brokerId = await PostBroker();
        var response = await client.GetAsync($"{_baseConnectionPath}/{brokerId}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ShouldReturnNotFoundForRandom()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseConnectionPath}/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CanGetStatus()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var brokerId = await PostBroker();
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseConnectionPath}/{brokerId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var status = JsonSerializer.Deserialize<ConnectionStatusResponse>(content);
        Assert.NotNull(status);
        Assert.NotNull(status!.ConnectionStatus);
        Assert.Equal(ClientConnectionStatus.Disconnected.ToString(), status!.ConnectionStatus);
    }
}
