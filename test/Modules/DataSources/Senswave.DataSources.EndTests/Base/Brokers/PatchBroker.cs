using MassTransit;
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
            Name = "name",
            Port = 123,
            ProtocolVersion = "protocol",
            Url = "url.com"
        }.Serialize();

        // Act
        var id = await PostBroker();
        var response = await client.PatchAsync($"{Paths.BrokersPath}/{id}", request);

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
            Name = Guid.NewGuid().ToString(),
            Port = 123,
            ProtocolVersion = "MqttV5"
        }.Serialize();

        // Act
        var id = await PostBroker();

        await AuthorizeClientAsUser(client);
        var response = await client.PatchAsync($"{Paths.BrokersPath}/{id}", request);
        var content = await response.Content.ReadAsStringAsync();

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
            Name = "name",
            Port = 123,
            ProtocolVersion = "protocol",
            Url = "url.com"
        }.Serialize();

        // Act
        var id = await PostBroker();

        await AuthorizeClientAsUser(client);
        var response = await client.PatchAsync($"{Paths.BrokersPath}/{id}", request);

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
            Name = "name",
            Port = 123,
            ProtocolVersion = "protocol",
            Url = "4#@#%$$#%#$%#$^#$)(*&^_)#$MJDFG123url.com"
        }.Serialize();

        // Act
        var id = await PostBroker();

        await AuthorizeClientAsUser(client);
        var response = await client.PatchAsync($"{Paths.BrokersPath}/{id}", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UserCanNotUpdateNotHisBroker()
    {
        // Arrange
        var request = new PatchBrokerRequest
        {
            ClientName = "clientName",
            Name = Guid.NewGuid().ToString()[..29],
            Port = 123,
            ProtocolVersion = "MqttV5"
        }.Serialize();

        var stealer = CreateClient();

        // Act
        var id = await PostBroker();
        await AuthorizeClientAsAdmin(stealer);
        var stealerResponse = await stealer.PatchAsync($"{Paths.BrokersPath}/{id}", request);
        var content = await stealerResponse.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, stealerResponse.StatusCode);
    }

    [Fact]
    public async Task UsersCannotPatchBrokersWithSameUrlAndPort()
    {
        // Arrange
        var client = CreateClient();
        var request = new PostBrokerRequest()
        {
            ClientName = "clientName",
            Name = Guid.NewGuid().ToString(),
            Url = Guid.NewGuid().ToString(),
            Port = 31777,
            ProtocolVersion = "MqttV5"
        };


        var client2 = CreateClient();
        var request2 = new PostBrokerRequest()
        {
            ClientName = "clientName",
            Name = Guid.NewGuid().ToString(),
            Url = Guid.NewGuid().ToString(),
            Port = 31777,
            ProtocolVersion = "MqttV5"
        };

        var patchRequest = new PatchBrokerRequest
        {
            Url = request.Url,
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var userReponse = await client.PostAsync(Paths.BrokersPath, request.Serialize());

        await AuthorizeClientAsAdmin(client2);
        var adminResponse = await client2.PostAsync(Paths.BrokersPath, request2.Serialize());
        var stringResponse = await adminResponse.Content.ReadAsStringAsync();
        var idResponse = JsonSerializer.Deserialize<IdResponse>(stringResponse);

        var failResponse = await client2.PatchAsync($"{Paths.BrokersPath}/{idResponse!.Id}", patchRequest);

        // Assert
        Assert.Equal(HttpStatusCode.Created, userReponse.StatusCode);
        Assert.Equal(HttpStatusCode.Created, adminResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, failResponse.StatusCode);
    }
}
