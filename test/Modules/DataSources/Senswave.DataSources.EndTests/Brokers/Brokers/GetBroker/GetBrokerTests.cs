using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Net;
using Xunit;

namespace Senswave.DataSources.EndTests.Brokers.Brokers.GetBroker;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class GetBrokerTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var id = await PostBroker();
        var response = await client.GetAsync($"{_baseBrokersPath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanGetHisBroker()
    {
        // Arrange
        var client = CreateClient();

        // Act
        await AuthorizeClientAsUser(client);
        var id = await PostBroker();
        var response = await client.GetAsync($"{_baseBrokersPath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UserCanNotGetNotHisBroker()
    {
        // Arrange
        var client = CreateClient();
        var stealer = CreateClient();


        // Act
        var id = await PostBroker();
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseBrokersPath}/{id}");
        await AuthorizeClientAsAdmin(stealer);
        var stealerResponse = await stealer.GetAsync($"{_baseBrokersPath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, stealerResponse.StatusCode);
    }
}

