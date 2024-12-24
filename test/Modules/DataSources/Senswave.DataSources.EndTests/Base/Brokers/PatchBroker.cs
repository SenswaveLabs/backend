using Senswave.DataSources.EndTests.Models;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Net;
using System.Text.Json;
using Xunit;

namespace Senswave.DataSources.EndTests.Base.Brokers;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class PatchBroker(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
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
        var response = await client.PatchAsync($"{_baseBrokersPath}/{id}", request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanUpdateHisBroker()
    {
        // Arrange
        var client = CreateClient();
        var request = new PatchBrokerRequest
        {
            ClientName = "clientName",
            Description = "description",
            Name = Guid.NewGuid().ToString()[..29],
            Port = 123,
            ProtocolVersion = "MqttV5"
        }.Serialize();

        // Act
        var id = await PostBroker();

        await AuthorizeClientAsUser(client);
        var response = await client.PatchAsync($"{_baseBrokersPath}/{id}", request);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task InvalidProtocolForBroker()
    {
        // Arrange
        var client = CreateClient();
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
        var response = await client.PatchAsync($"{_baseBrokersPath}/{id}", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ValidationIsWorking()
    {
        // Arrange
        var client = CreateClient();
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
        var response = await client.PatchAsync($"{_baseBrokersPath}/{id}", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UserCanNotUpdateNotHisBroker()
    {
        // Arrange
        var client = CreateClient();
        var request = new PatchBrokerRequest
        {
            ClientName = "clientName",
            Description = "description",
            Name = Guid.NewGuid().ToString()[..29],
            Port = 123,
            ProtocolVersion = "MqttV5"
        }.Serialize();

        var stealer = CreateClient();

        // Act
        var id = await PostBroker();

        await AuthorizeClientAsUser(client);
        var response = await client.PatchAsync($"{_baseBrokersPath}/{id}", request);
        await AuthorizeClientAsAdmin(stealer);
        var stealerResponse = await stealer.PatchAsync($"{_baseBrokersPath}/{id}", request);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, stealerResponse.StatusCode);
    }

    [Fact]
    public async Task UsersCannotCreateBrokersWithSameClientName()
    {
        // Arrange
        var client = CreateClient();
        var request = new PostBrokerRequest()
        {
            ClientName = "clientName",
            Name = Guid.NewGuid().ToString(),
            Description = "Seed 3123",
            Url = Guid.NewGuid().ToString(),
            Port = 31777,
            ProtocolVersion = "MqttV5"
        };
        var patchRequest = new PatchBrokerRequest
        {
            ClientName = "clientName"
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var userReponse = await client.PostAsync(_baseBrokersPath, request.Serialize());

        await AuthorizeClientAsAdmin(client);
        request.ClientName = Guid.NewGuid().ToString()[..29];
        var adminResponse = await client.PostAsync(_baseBrokersPath, request.Serialize());
        var stringResponse = await adminResponse.Content.ReadAsStringAsync();
        var idResponse = JsonSerializer.Deserialize<IdResponse>(stringResponse);
        var failResponse = await client.PatchAsync($"{_baseBrokersPath}/{idResponse!.Id}", patchRequest);

        // Assert
        Assert.Equal(HttpStatusCode.Created, userReponse.StatusCode);
        Assert.Equal(HttpStatusCode.Created, adminResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, failResponse.StatusCode);
    }
}
