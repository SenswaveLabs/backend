using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.Domain.Brokers.Services;
using Senswave.TestInfrastructure;
using Xunit;

namespace Senswave.DataSources.EndTests.BrokerTests.DeleteBrokers;

[Collection("Sequential")]
public class DeleteBroker(TestApiFactory factory) : BaseBrokerTest(factory)
{
    private const string _basePath = "api/datasources/brokers/connections";

    [Fact]
    public async Task BrokerDeletionUpdatesBrokerServices()
    {
        // Arrange
        var id = await CreateBroker();
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var path = $"{_basePath}/{id}";
        var connectionService = Factory.Services.GetService<IBrokerConnectionService>();

        // Act
        var firstConnectionResult = connectionService!.GetConnection(Guid.Parse(id));
        var response = await client.DeleteAsync(path);
        var getResponse = await client.GetAsync(path);
        var secondConnectionResult = connectionService!.GetConnection(Guid.Parse(id));

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        Assert.True(firstConnectionResult.IsSuccess);
        Assert.True(secondConnectionResult.IsFailure);
    }

    [Fact]
    public async Task UserCanDeleteBroker()
    {
        // Arrange
        var id = await CreateBroker();
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);

        // Act
        var path = $"{_basePath}/{id}";

        var response = await client.DeleteAsync(path);
        var getResponse = await client.GetAsync(path);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task CannotDeleteNotExistingBroker()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var id = Guid.NewGuid();

        // Act
        var response = await client.DeleteAsync($"{_basePath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();
        var guid = Guid.NewGuid();

        // Act
        var response = await client.DeleteAsync($"{_basePath}/{guid}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}