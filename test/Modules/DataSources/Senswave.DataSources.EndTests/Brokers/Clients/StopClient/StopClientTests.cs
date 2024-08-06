using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Net;
using Xunit;

namespace Senswave.DataSources.EndTests.Brokers.Clients.StopClient;

[Collection("Base E2E Tests Collection")]
public class StopClientTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var brokerId = await PostBroker();
        var response = await client.DeleteAsync($"{_baseConnectionPath}/{brokerId}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task NotOwnerCannotStopClient()
    {
        // Arrange
        var client = CreateClient();

        // Act
        await AuthorizeClientAsAdmin(client);
        var brokerId = await PostBroker();
        var response = await client.GetAsync($"{_baseConnectionPath}/{brokerId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
