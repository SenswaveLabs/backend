using Senswave.TestInfrastructure;
using Senswave.TestInfrastructure.BaseTest;
using System.Net;
using Xunit;

namespace Senswave.DataSources.EndTests.BrokerTests.GetBroker;

[Collection("Sequential")]
public class GetBrokerTests(TestApiFactory factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();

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
        var client = Factory.CreateClient();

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
        var client = Factory.CreateClient();
        var stealer = Factory.CreateClient();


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

