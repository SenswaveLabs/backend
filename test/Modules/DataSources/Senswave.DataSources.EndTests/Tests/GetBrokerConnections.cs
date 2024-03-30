using Senswave.TestInfrastructure;
using System.Net;
using System.Text.Json;
using Xunit;

namespace Senswave.DataSources.EndTests.Tests;

public class GetBrokerConnections(TestApiFactory factory) : BaseEndToEndTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        
        // Act
        var response = await _client.GetAsync("/api/datasource/brokerconnections");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetBrokerConnection()
    {
        // Arrange
        await AuthorizeClient();

        // Act
        var response = await _client.GetAsync("/api/datasource/brokerconnections");
        var responseContent = await response.Content.ReadAsStringAsync();
        var brokerConnections = JsonSerializer.Deserialize<IList<object>>(responseContent) ?? [];
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);
        Assert.Single(brokerConnections);
    }

    [Fact]
    public async Task FailsToGetSecondPage()
    {
        // Arrange
        await AuthorizeClient();

        // Act
        var response = await _client.GetAsync("/api/datasource/brokerconnections?page=2");
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
