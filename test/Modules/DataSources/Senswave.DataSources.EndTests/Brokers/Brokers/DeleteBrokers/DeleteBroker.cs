using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Xunit;

namespace Senswave.DataSources.EndTests.Brokers.Brokers.DeleteBrokers;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class DeleteBroker(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task UserCanDeleteBroker()
    {
        // Arrange
        var client = CreateClient();

        // Act
        await AuthorizeClientAsUser(client);
        var id = await PostBroker();

        var response = await client.DeleteAsync($"{_baseBrokersPath}/{id}");
        var getResponse = await client.GetAsync($"{_baseBrokersPath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        var guid = Guid.NewGuid();

        // Act
        var response = await client.DeleteAsync($"{_baseBrokersPath}/{guid}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}