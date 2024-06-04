using Senswave.DataSources.Domain.Connection.Enums;
using Senswave.DataSources.EndTests.ConnectionTests.ConnectionStatus;
using Senswave.DataSources.EndTests.ConnectionTests.StartConnection;
using Senswave.TestInfrastructure;
using Senswave.TestInfrastructure.BaseTest;
using Senswave.TestInfrastructure.Extensions;
using System.Net;
using System.Text.Json;
using Xunit;

namespace Senswave.DataSources.EndTests.ConnectionTests.StopConnection;

[Collection("Sequential")]
public class StopConnectionTests(TestApiFactory apiFactory) : BaseFeatureTest(apiFactory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var brokerId = await PostBroker();
        var response = await client.DeleteAsync($"{_baseConnectionPath}/{brokerId}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanStopConnection()
    {
        // Arrange
        var client = Factory.CreateClient();
        var startRequest = new StartConnectionRequest()
        {
            Password = "TestTest",
            Username = "TestTest"
        }.Serialize();

        // Act
        var brokerId = await PostBroker();
        await AuthorizeClientAsUser(client);

        var startResponse = await client.PostAsync($"{_baseConnectionPath}/{brokerId}", startRequest);
        var stopResponse = await client.DeleteAsync($"{_baseConnectionPath}/{brokerId}");
        var response = await client.GetAsync($"{_baseConnectionPath}/{brokerId}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, startResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, stopResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var status = JsonSerializer.Deserialize<ConnectionStatusResponse>(content);
        Assert.NotNull(status);
        Assert.Equal(ClientConnectionStatus.Disconnected.ToString(), status!.ConnectionStatus);
    }

    [Fact]
    public async Task RnadomUserCanNotStopConnection()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var brokerId = await PostBroker();
        await AuthorizeClientAsAdmin(client);
        var response = await client.GetAsync($"{_baseConnectionPath}/{brokerId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
