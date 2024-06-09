using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.Domain.Connection.Services;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestFixtures;
using Senswave.TestInfrastructure.TestFixtures.Models;
using System.Net;
using Xunit;

namespace Senswave.DataSources.EndTests.BrokerTests.PostBroker;

[Collection("Base E2E Tests Collection")]
public class PostBroker(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    private const string _basePath = "api/datasources/brokers";

    [Fact]
    public async Task PostBrokerDoesNotCreateConnection()
    {
        // Arrange
        var connectionService = Factory.Services.GetService<IConnectionClientService>();

        // Act
        var id = await PostBroker();

        var service = connectionService!.GetConnection(id);

        // Assert
        Assert.True(service.IsFailure);
    }

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();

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
        var client = Factory.CreateClient();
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
        var client = Factory.CreateClient();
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
        var client = Factory.CreateClient();
        var request = new PostBrokerRequest()
        {
            Name = "Seed Connection",
            Description = "Seed Connection",
            Username = "Seed",
            Password = "Seed123!",
            Url = "da9c85bf397c4910b03ad4656cf8cd67.s1.eu.hivemq.cloud",
            ClientName = "Seed Connection",
            Port = 1883,
            ProtocolVersion = "MqttV5"
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        await client.PostAsync(_basePath, request);
        var response = await client.PostAsync(_basePath, request);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task UrlAndPortAlreadyUsed()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PostBrokerRequest()
        {
            Name = "Seed Connection 2",
            Description = "Seed Connection",
            Username = "Seed",
            Password = "Seed123!",
            Url = "ancd",
            ClientName = "Seed Connection",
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
        var client = Factory.CreateClient();
        var request = new PostBrokerRequest()
        {
            Name = "TEST Seed Connection 2",
            Description = "Seed Connection",
            Username = "Seed",
            Password = "Seed123!",
            Url = "testtest",
            ClientName = "Seed Connection",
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
        var client = Factory.CreateClient();
        var request = new PostBrokerRequest()
        {
            Name = "Seed Connection 231",
            Description = "Seed Connection 3123",
            Username = "Seed",
            Password = "Seed123!",
            Url = "da9c8.s1.eu.hivemq.cloud",
            ClientName = Guid.NewGuid().ToString()[..29],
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
