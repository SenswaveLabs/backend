using Senswave.DataSources.EndTests.BrokerTests.GetBrokers;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestFixtures;
using System.Net;
using System.Text.Json;
using Xunit;

namespace Senswave.DataSources.EndTests.BrokerTests.NewFolder;

[Collection("Base E2E Tests Collection")]
public class GetBrokers(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var response = await client.GetAsync(_baseBrokersPath);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetBroker()
    {
        // Arrange
        var client = Factory.CreateClient();
        await PostBroker();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync(_baseBrokersPath);
        var responseContent = await response.Content.ReadAsStringAsync();
        var brokerConnections = JsonSerializer.Deserialize<BrokerListDto>(responseContent) ?? new();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(responseContent);
        Assert.True(brokerConnections.Items.Count() > 0);
    }

    [Fact]
    public async Task FailsToGetSecondPage()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseBrokersPath}?size=3000&page=2");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
