using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Net;
using Xunit;

namespace Senswave.DataSources.EndTests.Base.Clients;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class StopClientTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();

        // Act
        var brokerId = await PostBroker();
        var response = await client.DeleteAsync(Paths.ClientsPath(brokerId));

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task FailsToStopNotWorkingClient()
    {
        // Arrange
        var client = CreateUnauthorizedClient();

        // Act
        var brokerId = await PostBroker();
        await AuthorizeClientAsUser(client);

        var stopResponse = await client.DeleteAsync(Paths.ClientsPath(brokerId));

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, stopResponse.StatusCode);
    }
}
