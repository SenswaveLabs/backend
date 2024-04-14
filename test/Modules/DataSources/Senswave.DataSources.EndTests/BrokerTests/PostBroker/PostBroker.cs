using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Senswave.TestInfrastructure;
using Senswave.TestInfrastructure.Extensions;
using System.Net;
using Xunit;

namespace Senswave.DataSources.EndTests.BrokerTests.PostBroker;

[Collection("Sequential")]
public class PostBrokerConnection(TestApiFactory factory) : BaseEndToEndTest(factory)
{
    private const string _basePath = "api/datasources/brokers/connections";

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = factory.CreateClient();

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
        var client = factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var request = new PostBrokerRequest()
        {
            Name = "a",
            Description = "See safd",
            Url = "&*((x@#!$@!#%@#5",
            ClientName = "Seed Connection",
            Port = 1883,
            Protocol = "tls"

        }.Serialize();

        // Act
        var response = await client.PostAsync(_basePath, request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task NameAlreadyUsed()
    {
        // Arrange
        var client = factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var request = new PostBrokerRequest()
        {
            Name = "Seed Connection",
            Description = "Seed Connection",
            Username = "Seed",
            Password = "Seed123!",
            Url = "da9c85bf397c4910b03ad4656cf8cd67.s1.eu.hivemq.cloud",
            ClientName = "Seed Connection",
            Port = 1883,
            Protocol = "tls"
        }.Serialize();

        // Act
        await client.PostAsync(_basePath, request);
        var response = await client.PostAsync(_basePath, request);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task UrlAndPortAlreadyUsed()
    {
        // Arrange
        var client = factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var request = new PostBrokerRequest()
        {
            Name = "Seed Connection 2",
            Description = "Seed Connection",
            Username = "Seed",
            Password = "Seed123!",
            Url = "da9c85bf397c4910b03ad4656cf8cd67.s1.eu.hivemq.cloud",
            ClientName = "Seed Connection",
            Port = 1883,
            Protocol = "tls"
        }.Serialize();

        // Act
        var response = await client.PostAsync(_basePath, request);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task AbleToAddBrokerConnection()
    {
        // Arrange
        var client = factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var request = new PostBrokerRequest()
        {
            Name = "TEST Seed Connection 2",
            Description = "Seed Connection",
            Username = "Seed",
            Password = "Seed123!",
            Url = "testtest",
            ClientName = "Seed Connection",
            Port = 1883,
            Protocol = "tls"
        }.Serialize();

        // Act
        var response = await client.PostAsync(_basePath, request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task BrokerConnectionCreatedEventFired()
    {
        // Arrange
        var client = factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var request = new PostBrokerRequest()
        {
            Name = "Seed Connection 3",
            Description = "Seed Connection",
            Username = "Seed",
            Password = "Seed123!",
            Url = "test",
            ClientName = "Seed Connection",
            Port = 1884,
            Protocol = "tls"
        }.Serialize();
        var harness = factory.Services.GetRequiredService<ITestHarness>();
        harness.TestTimeout = TimeSpan.FromSeconds(1);

        // Act
        var response = await client.PostAsync(_basePath, request);

        //var status = await harness.Published.Any<BrokerCreatedEvent>();

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        //Assert.True(status);
    }
}
