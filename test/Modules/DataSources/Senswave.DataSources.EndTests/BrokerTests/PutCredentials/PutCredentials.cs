using Microsoft.Extensions.DependencyInjection;
using MQTTnet.Client;
using Senswave.DataSources.Application.Brokers.Models;
using Senswave.DataSources.Domain.Brokers.Services;
using Senswave.TestInfrastructure;
using Senswave.TestInfrastructure.Extensions;
using System.Net;
using Xunit;

namespace Senswave.DataSources.EndTests.BrokerTests.PutCredentials;

[Collection("Sequential")]
public class PutCredentials(TestApiFactory factory) : BaseBrokerTest(factory)
{
    private const string _basePath = "api/datasources/brokers/connections";

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();
        var id = await CreateBroker();

        var request = new PutCredentialsRequest
        {
            Password = "password",
            Username = "username"
        }.Serialize();

        // Act
        var response = await client.PutAsync($"{_basePath}/{id}/credentials", request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanUpdateHisBrokerCredentials()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var id = await CreateBroker();
        var request = new PutCredentialsRequest
        {
            Password = "password",
            Username = "username"
        }.Serialize();

        // Act
        var response = await client.PutAsync($"{_basePath}/{id}/credentials", request);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task ValidationIsWorking()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var id = await CreateBroker();
        var request = new PutCredentialsRequest
        {
            Password = Guid.NewGuid().ToString(),
            Username = "username"
        }.Serialize();

        // Act
        var response = await client.PutAsync($"{_basePath}/{id}/credentials", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UserCanNotUpdateNotHisBroker()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var id = await CreateBroker();
        var request = new PutCredentialsRequest
        {
            Password = "password",
            Username = "username"
        }.Serialize();

        var stealer = Factory.CreateClient();
        await AuthorizeClientAsUser(stealer);

        // Act
        var response = await client.PutAsync($"{_basePath}/{id}/credentials", request);
        var stealerResponse = await stealer.PutAsync($"{_basePath}/{id}/credentials", request);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, stealerResponse.StatusCode);
    }
}
