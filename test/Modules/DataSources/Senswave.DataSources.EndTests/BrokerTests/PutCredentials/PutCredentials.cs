using Senswave.TestInfrastructure;
using Senswave.TestInfrastructure.BaseTest;
using Senswave.TestInfrastructure.Extensions;
using System.Net;
using Xunit;

namespace Senswave.DataSources.EndTests.BrokerTests.PutCredentials;

[Collection("Sequential")]
public class PutCredentials(TestApiFactory factory) : BaseFeatureTest(factory)
{
    private const string _basePath = "api/datasources/brokers";

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PutCredentialsRequest
        {
            Password = "password",
            Username = "username"
        }.Serialize();

        // Act
        var id = await PostBroker();
        var response = await client.PutAsync($"{_basePath}/{id}/credentials", request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanUpdateHisBrokerCredentials()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PutCredentialsRequest
        {
            Password = "password",
            Username = "username"
        }.Serialize();

        // Act
        var id = await PostBroker();
        await AuthorizeClientAsUser(client);
        var response = await client.PutAsync($"{_basePath}/{id}/credentials", request);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task ValidationIsWorking()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PutCredentialsRequest
        {
            Password = Guid.NewGuid().ToString(),
            Username = "username"
        }.Serialize();

        // Act
        var id = await PostBroker();
        await AuthorizeClientAsUser(client);
        var response = await client.PutAsync($"{_basePath}/{id}/credentials", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UserCanNotUpdateNotHisBroker()
    {
        // Arrange
        var client = Factory.CreateClient();
        var stealer = Factory.CreateClient();
        var request = new PutCredentialsRequest
        {
            Password = "password",
            Username = "username"
        }.Serialize();

        // Act
        var id = await PostBroker();
        await AuthorizeClientAsUser(client);
        var response = await client.PutAsync($"{_basePath}/{id}/credentials", request);
        await AuthorizeClientAsAdmin(stealer);
        var stealerResponse = await stealer.PutAsync($"{_basePath}/{id}/credentials", request);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, stealerResponse.StatusCode);
    }
}
