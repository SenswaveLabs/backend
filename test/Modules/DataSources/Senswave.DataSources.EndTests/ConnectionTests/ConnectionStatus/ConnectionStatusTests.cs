using Senswave.DataSources.Domain.Connection.Enums;
using Senswave.TestInfrastructure;
using Senswave.TestInfrastructure.BaseTest;
using System.Net;
using System.Text.Json;
using Xunit;

namespace Senswave.DataSources.EndTests.ConnectionTests.ConnectionStatus;

[Collection("Sequential")]
public class ConnectionStatusTests(TestApiFactory apiFactory) : BaseFeatureTest(apiFactory)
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
