using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.Domain.Connection.Services;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestFixtures;
using System.Net;
using Xunit;

namespace Senswave.DataSources.EndTests.ConnectionTests.StartConnection;

[Collection("Base E2E Tests Collection")]
public class StartConnectionTests(BaseTestEnvironment apiFactory) : BaseFeatureTest(apiFactory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new StartConnectionRequest()
            .Serialize();

        // Act
        var brokerId = await PostBroker();
        var response = await client.PostAsync($"{_baseConnectionPath}/{brokerId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanStartConnection()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new StartConnectionRequest() 
        {
            Password = "TestTest123!",
            Username = "TestTest123!"
        }.Serialize();

        using var scope = Factory.Server.Services.CreateScope();

        // Act
        var brokerId = await PostBroker();
        var clientsService = scope.ServiceProvider.GetRequiredService<IConnectionClientService>();
        await clientsService.StopAndRemoveConnection(brokerId);
        var connectionWasStopped = clientsService.GetConnection(brokerId);

        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync($"{_baseConnectionPath}/{brokerId}", request);
        var connection = clientsService.GetConnection(brokerId);

        // Assert
        Assert.True(connectionWasStopped.IsFailure);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.True(connection.IsSuccess);
    }

    [Fact]
    public async Task RandomUserCanNotStartConnection()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new StartConnectionRequest()
        {
            Password = "TestTest123!",
            Username = "TestTest123!"
        }.Serialize();

        // Act
        var brokerId = await PostBroker();
        await AuthorizeClientAsAdmin(client);
        var response = await client.PostAsync($"{_baseConnectionPath}/{brokerId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ValidationWorks()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new StartConnectionRequest()
            .Serialize();

        // Act
        var brokerId = await PostBroker();
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync($"{_baseConnectionPath}/{brokerId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
