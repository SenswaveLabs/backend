using Senswave.TestInfrastructure;
using System.Net;
using System.Text.Json;
using Xunit;

namespace Senswave.DataSources.EndTests.BrokerTests.NewFolder;

[Collection("Sequential")]
public class GetBrokers(TestApiFactory factory) : BaseEndToEndTest(factory)
{
    private const string _basePath = "api/datasources/brokers";

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var response = await client.GetAsync($"{_basePath}/connections");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetBrokerConnection()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);

        // Act
        var response = await client.GetAsync($"{_basePath}/connections");
        var responseContent = await response.Content.ReadAsStringAsync();
        var brokerConnections = JsonSerializer.Deserialize<IList<object>>(responseContent) ?? [];
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);
        Assert.True(brokerConnections.Count > 0);
    }

    [Fact]
    public async Task FailsToGetSecondPage()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);

        // Act
        var response = await client.GetAsync($"{_basePath}/connections?size=300&page=2");
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
