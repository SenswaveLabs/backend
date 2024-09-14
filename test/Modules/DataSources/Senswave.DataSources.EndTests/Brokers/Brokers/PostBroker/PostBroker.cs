using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Net;
using Xunit;

namespace Senswave.DataSources.EndTests.Brokers.Brokers.PostBroker;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class PostBroker(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    private const string _basePath = "api/datasources/brokers";

    [Fact]
    public async Task PostBrokerDoesNotCreateConnection()
    {
        // Arrange
        var connectionService = Services.GetRequiredService<IClientService>();

        // Act
        var id = await PostBroker();

        var service = connectionService!.GetClient(id);

        // Assert
        Assert.True(service.IsFailure);
    }

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();

        var request = new PostBrokerRequest()
            .Serialize();

        // Act
        var response = await client.PostAsync(_basePath, request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task IsValidationEnabled()
    {
        // Arrange
        var client = CreateClient();
        var request = new PostBrokerRequest()
        {
            Name = "a",
            Description = "See safd",
            Url = "&*((x@#!$@!#%@#5",
            ClientName = "Seed Connection",
            Port = 1883,
            ProtocolVersion = "MqttV5"

        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(_basePath, request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task IsValidationEnabledProtoclVersion()
    {
        // Arrange
        var client = CreateClient();
        var request = new PostBrokerRequest()
        {
            Name = "asdf",
            Description = "See safd",
            Url = "google.com",
            ClientName = "Seed Connection",
            Port = 1883,
            ProtocolVersion = "sdfg"

        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(_basePath, request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task NameAlreadyUsed()
    {
        // Arrange
        var client = CreateClient();
        var request = new PostBrokerRequest()
        {
            Name = Guid.NewGuid().ToString(),
            Description = "Seed Connection",
            Url = Guid.NewGuid().ToString(),
            ClientName = Guid.NewGuid().ToString(),
            Port = 1883,
            ProtocolVersion = "MqttV5"
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var creationResponse = await client.PostAsync(_basePath, request);
        var response = await client.PostAsync(_basePath, request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, creationResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task UrlAndPortAlreadyUsed()
    {
        // Arrange
        var client = CreateClient();
        var request = new PostBrokerRequest()
        {
            Name = Guid.NewGuid().ToString(),
            Description = "Seed Connection",
            Url = Guid.NewGuid().ToString(),
            ClientName = Guid.NewGuid().ToString(),
            Port = 1883,
            ProtocolVersion = "MqttV5"
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(_basePath, request);
        var response2 = await client.PostAsync(_basePath, request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, response2.StatusCode);
    }

    [Fact]
    public async Task AbleToAddBroker()
    {
        // Arrange
        var client = CreateClient();
        var request = new PostBrokerRequest()
        {
            Name = Guid.NewGuid().ToString(),
            Description = "Seed Connection",
            Url = Guid.NewGuid().ToString(),
            ClientName = Guid.NewGuid().ToString(),
            Port = 1883,
            ProtocolVersion = "MqttV311"
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(_basePath, request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task UsersCannotCreateBrokersWithSameClientName()
    {
        // Arrange
        var client = CreateClient();
        var request = new PostBrokerRequest()
        {
            Name = Guid.NewGuid().ToString(),
            Description = "Seed Connection 3123",
            Url = Guid.NewGuid().ToString(),
            ClientName = Guid.NewGuid().ToString(),
            Port = 2137,
            ProtocolVersion = "MqttV310"
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(_basePath, request);

        await AuthorizeClientAsAdmin(client);
        var failResponse = await client.PostAsync(_basePath, request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, failResponse.StatusCode);
    }
}
