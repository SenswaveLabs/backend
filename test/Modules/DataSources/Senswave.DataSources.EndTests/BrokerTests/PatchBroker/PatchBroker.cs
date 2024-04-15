using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.Application.Brokers.Models;
using Senswave.DataSources.Domain.Brokers.Services;
using Senswave.TestInfrastructure;
using Senswave.TestInfrastructure.Extensions;
using System.Net;
using Xunit;

namespace Senswave.DataSources.EndTests.BrokerTests.PatchBroker;

[Collection("Sequential")]
public class PatchBroker(TestApiFactory factory) : BaseBrokerTest(factory)
{
    private const string _basePath = "api/datasources/brokers/connections";

    [Fact]
    public async Task BrokerPatchAffectsService()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var id = await CreateBroker();

        var request = new PatchBrokerRequest
        {
            ClientName = "clientName2345",
            Description = "description",
            Name = "name",
            Port = 123,
            Protocol = "protocol",
            Url = "url.com"
        }.Serialize();

        var connectionService = Factory.Services.GetService<IBrokerConnectionService>();

        // Act
        var response = await client.PatchAsync($"{_basePath}/{id}", request);
        var service = connectionService!.GetConnection(Guid.Parse(id));
        var connection = (BrokerConnection)service.Data;

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal("clientName2345", connection.MqttClient.Options.ClientOptions.ClientId);
    }

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();
        var id = await CreateBroker();

        var request = new PatchBrokerRequest
        {
            ClientName = "clientName",
            Description = "description",
            Name = "name",
            Port = 123,
            Protocol = "protocol",
            Url = "url.com"
        }.Serialize();

        // Act
        var response = await client.PatchAsync($"{_basePath}/{id}", request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanUpdateHisBroker()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var id = await CreateBroker();

        var request = new PatchBrokerRequest
        {
            ClientName = "clientName",
            Description = "description",
            Name = "name",
            Port = 123,
            Protocol = "protocol",
            Url = "url.com"
        }.Serialize();

        // Act
        var response = await client.PatchAsync($"{_basePath}/{id}", request);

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

        var request = new PatchBrokerRequest
        {
            ClientName = "clientName",
            Description = "description",
            Name = "name",
            Port = 123,
            Protocol = "protocol",
            Url = "4#@#%$$#%#$%#$^#$)(*&^_)#$MJDFG123url.com"
        }.Serialize();

        // Act
        var response = await client.PatchAsync($"{_basePath}/{id}", request);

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
        var request = new PatchBrokerRequest
        {
            ClientName = "clientName",
            Description = "description",
            Name = "name",
            Port = 123,
            Protocol = "protocol",
            Url = "url.com"
        }.Serialize();

        var stealer = Factory.CreateClient();
        await AuthorizeClientAsUser(stealer);

        // Act
        var response = await client.PatchAsync($"{_basePath}/{id}", request);
        var stealerResponse = await stealer.PatchAsync($"{_basePath}/{id}", request);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, stealerResponse.StatusCode);
    }
}
