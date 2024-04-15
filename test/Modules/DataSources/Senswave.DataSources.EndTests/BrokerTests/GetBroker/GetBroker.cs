using Senswave.TestInfrastructure;
using System.Net;
using Xunit;

namespace Senswave.DataSources.EndTests.BrokerTests.GetBroker;

[Collection("Sequential")]
public class GetBroker(TestApiFactory factory) : BaseBrokerTest(factory)
{
    private const string _basePath = "api/datasources/brokers/connections";

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();
        var id = await CreateBroker();

        // Act
        var response = await client.GetAsync($"{_basePath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanGetHisBroker()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var id = await CreateBroker();

        // Act
        var response = await client.GetAsync($"{_basePath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UserCanNotGetNotHisBroker()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var id = await CreateBroker();

        var stealer = Factory.CreateClient();
        await AuthorizeClientAsUser(stealer);

        // Act
        var response = await client.GetAsync($"{_basePath}/{id}");
        var stealerResponse = await stealer.GetAsync($"{_basePath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, stealerResponse.StatusCode);
    }
}

