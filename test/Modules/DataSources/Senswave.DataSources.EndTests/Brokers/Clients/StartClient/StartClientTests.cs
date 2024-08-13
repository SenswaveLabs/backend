using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Net;
using Xunit;

namespace Senswave.DataSources.EndTests.Brokers.Clients.StartClient;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class StartClientTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        var request = new StartClientRequest()
            .Serialize();

        // Act
        var brokerId = await PostBroker();
        var response = await client.PostAsync($"{_baseClientsPath}/{brokerId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task RandomUserCanNotStartConnection()
    {
        // Arrange
        var client = CreateClient();
        var request = new StartClientRequest()
        {
            Password = "TestTest123!",
            Username = "TestTest123!"
        }.Serialize();

        // Act
        var brokerId = await PostBroker();
        await AuthorizeClientAsAdmin(client);
        var response = await client.PostAsync($"{_baseClientsPath}/{brokerId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ValidationWorks()
    {
        // Arrange
        var client = CreateClient();
        var request = new StartClientRequest()
            .Serialize();

        // Act
        var brokerId = await PostBroker();
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync($"{_baseClientsPath}/{brokerId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
