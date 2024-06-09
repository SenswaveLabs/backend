using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestFixtures;
using Senswave.TestInfrastructure.TestFixtures.Models;
using System.Net;
using System.Text.Json;
using Xunit;

namespace Senswave.DataSources.EndTests.BrokerTests.PatchBroker;

[Collection("Base E2E Tests Collection")]
public class PatchBroker(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    private const string _basePath = "api/datasources/brokers";

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PatchBrokerRequest
        {
            ClientName = "clientName",
            Description = "description",
            Name = "name",
            Port = 123,
            ProtocolVersion = "protocol",
            Url = "url.com"
        }.Serialize();

        // Act
        var id = await PostBroker();
        var response = await client.PatchAsync($"{_basePath}/{id}", request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanUpdateHisBroker()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PatchBrokerRequest
        {
            ClientName = "clientName",
            Description = "description",
            Name = "name",
            Port = 123,
            ProtocolVersion = "MqttV5",
            Url = "url.com"
        }.Serialize();

        // Act
        var id = await PostBroker();

        await AuthorizeClientAsUser(client);
        var response = await client.PatchAsync($"{_basePath}/{id}", request);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task InvalidProtocolForBroker()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PatchBrokerRequest
        {
            ClientName = "clientName",
            Description = "description",
            Name = "name",
            Port = 123,
            ProtocolVersion = "protocol",
            Url = "url.com"
        }.Serialize();

        // Act
        var id = await PostBroker();

        await AuthorizeClientAsUser(client);
        var response = await client.PatchAsync($"{_basePath}/{id}", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ValidationIsWorking()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PatchBrokerRequest
        {
            ClientName = "clientName",
            Description = "description",
            Name = "name",
            Port = 123,
            ProtocolVersion = "protocol",
            Url = "4#@#%$$#%#$%#$^#$)(*&^_)#$MJDFG123url.com"
        }.Serialize();

        // Act
        var id = await PostBroker();

        await AuthorizeClientAsUser(client);
        var response = await client.PatchAsync($"{_basePath}/{id}", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UserCanNotUpdateNotHisBroker()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PatchBrokerRequest
        {
            ClientName = "clientName",
            Description = "description",
            Name = "name",
            Port = 123,
            ProtocolVersion = "MqttV5",
            Url = "url.com"
        }.Serialize();

        var stealer = Factory.CreateClient();

        // Act
        var id = await PostBroker();

        await AuthorizeClientAsUser(client);
        var response = await client.PatchAsync($"{_basePath}/{id}", request);
        await AuthorizeClientAsAdmin(stealer);
        var stealerResponse = await stealer.PatchAsync($"{_basePath}/{id}", request);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, stealerResponse.StatusCode);
    }

    [Fact]
    public async Task UsersCannotCreateBrokersWithSameClientName()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PostBrokerRequest()
        {
            Name = "Seed 231",
            Description = "Seed 3123",
            Username = "Seed",
            Password = "Seed123!",
            Url = "da9cFGHDF8.s1.eu.hivemq.cloud",
            ClientName = "clientName",
            Port = 31777,
            ProtocolVersion = "MqttV5"
        };
        var patchRequest = new PatchBrokerRequest
        {
            ClientName = "clientName"
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var userReponse = await client.PostAsync(_basePath, request.Serialize());

        await AuthorizeClientAsAdmin(client);
        request.ClientName = Guid.NewGuid().ToString()[..29];
        var adminResponse = await client.PostAsync(_basePath, request.Serialize());
        var stringResponse = await adminResponse.Content.ReadAsStringAsync();
        var idResponse = JsonSerializer.Deserialize<IdResponse>(stringResponse);
        var failResponse = await client.PatchAsync($"{_basePath}/{idResponse!.Id}", patchRequest);

        // Assert
        Assert.Equal(HttpStatusCode.Created, userReponse.StatusCode);
        Assert.Equal(HttpStatusCode.Created, adminResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, failResponse.StatusCode);
    }
}
