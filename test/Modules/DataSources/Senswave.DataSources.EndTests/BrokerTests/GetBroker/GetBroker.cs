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
        var client = factory.CreateClient();
        var id = await CreateBrokerForAdmin();

        // Act
        var response = await client.GetAsync($"{_basePath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanGetHisBroker()
    {
        // Arrange
        var client = factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var id = await CreateBrokerForAdmin();

        // Act
        var response = await client.GetAsync($"{_basePath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}

