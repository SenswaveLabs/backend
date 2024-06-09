using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.Domain.Connection.Services;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestFixtures;
using Xunit;

namespace Senswave.DataSources.EndTests.BrokerTests.DeleteBrokers;

[Collection("Base E2E Tests Collection")]
public class DeleteBroker(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task BrokerDeletionDoesNotAffectBrokerServicesIfNotWorking()
    {
        // Arrange
        var client = Factory.CreateClient();
        var connectionService = Factory.Services.GetService<IConnectionClientService>();

        // Act
        var id = await PostBroker();
        await AuthorizeClientAsUser(client);

        var firstConnectionResult = connectionService!.GetConnection(id);
        var response = await client.DeleteAsync($"{_baseBrokersPath}/{id}");

        var secondConnectionResult = connectionService!.GetConnection(id);
        var getResponse = await client.GetAsync($"{_baseBrokersPath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        Assert.True(firstConnectionResult.IsFailure);
        Assert.True(secondConnectionResult.IsFailure);
    }

    [Fact]
    public async Task UserCanDeleteBroker()
    {
        // Arrange
        var client = Factory.CreateClient();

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
        var client = Factory.CreateClient();
        var guid = Guid.NewGuid();

        // Act
        var response = await client.DeleteAsync($"{_baseBrokersPath}/{guid}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}