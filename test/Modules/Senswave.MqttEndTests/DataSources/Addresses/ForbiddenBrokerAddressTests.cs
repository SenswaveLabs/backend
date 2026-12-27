using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.BrokerConnection.Interfaces;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Enums;
using Senswave.DataSources.Domain.Brokers.Brokers.ValueObjects;
using Senswave.DataSources.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using Senswave.TestInfrastructure.TestSetup.Models;
using Senswave.Users.Domain.Entity;
using System.Net.Sockets;
using System.Text.Json.Nodes;

namespace Senswave.MqttEndTests.DataSources.Addresses;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class ForbiddenBrokerAddressTests(PublicOnlyMqttTestEnvironment factory)
    : MqttFeatureTest(factory), IClassFixture<PublicOnlyMqttTestEnvironment>
{
    private const string NotReachableCode = "YourServerIsNotReachable";

    [Theory]
    [InlineData("localhost")]
    [InlineData("127.0.0.1")]
    [InlineData("127.1")]
    [InlineData("0.0.0.0")]
    public async Task WorkingBrokerOnForbiddenAddressAnswersLikeUnreachableOne(string host)
    {
        // Arrange
        await DeleteBroker();
        var client = CreateClient();
        await AuthorizeClientAsUser(client);

        // Act
        var working = await client.PostAsync(Paths.BrokersPath, CreateRequest(host, MqttFixture.Port));
        var closed = await client.PostAsync(Paths.BrokersPath, CreateRequest(host, GetClosedPort()));

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, working.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, closed.StatusCode);
        Assert.Equal([NotReachableCode], await GetErrorCodes(working));
        Assert.Equal([NotReachableCode], await GetErrorCodes(closed));
    }

    [Fact]
    public async Task BrokerCannotBeMovedToForbiddenAddress()
    {
        // Arrange
        var brokerId = await SaveBroker($"{Guid.NewGuid()}.example.com", 1883);
        var client = CreateClient();
        await AuthorizeClientAsUser(client);

        var request = RequestFactory.CreatePatchBrokerRequest(
            url: MqttFixture.Hostname,
            port: MqttFixture.Port,
            password: MqttFixture.Password,
            username: MqttFixture.Username).Serialize();

        // Act
        var response = await client.PatchAsync($"{Paths.BrokersPath}/{brokerId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal([NotReachableCode], await GetErrorCodes(response));
    }

    [Fact]
    public async Task ClientOfSavedBrokerDoesNotConnectToForbiddenAddress()
    {
        // Arrange
        var brokerId = await SaveBroker(MqttFixture.Hostname, MqttFixture.Port);
        var client = CreateClient();
        await AuthorizeClientAsUser(client);

        var request = RequestFactory.CreateStartClient(
            username: MqttFixture.Username,
            password: MqttFixture.Password).Serialize();

        // Act
        var response = await client.PostAsync(Paths.ClientsPath(brokerId), request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True(Services.GetRequiredService<IClientService>().GetClient(brokerId).IsFailure);
    }

    private HttpContent CreateRequest(string host, int port) => RequestFactory.CreatePostBrokerRequest(
        name: Guid.NewGuid().ToString(),
        clientName: Guid.NewGuid().ToString(),
        url: host,
        port: port,
        protocolVersion: MqttFixture.Version,
        useTls: MqttFixture.UseTls,
        password: MqttFixture.Password,
        username: MqttFixture.Username).Serialize();

    private async Task<Guid> SaveBroker(string host, int port)
    {
        await DeleteBroker();

        using var scope = Services.CreateScope();
        var owner = await scope.ServiceProvider.GetRequiredService<UserManager<User>>().FindByEmailAsync("user@gmail.com");
        var context = scope.ServiceProvider.GetRequiredService<DataSourcesContext>();

        var broker = new Broker
        {
            OwnerId = owner!.Id,
            Name = Guid.NewGuid().ToString(),
            BrokerInfo = new BrokerInfo
            {
                Url = host,
                Port = port,
                ClientName = Guid.NewGuid().ToString(),
                ProtocolVersion = BrokerProtocolVersion.MqttV5,
            },
        };

        context.Add(broker);
        await context.SaveChangesAsync();

        return broker.Id;
    }

    private static int GetClosedPort()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();

        return ((IPEndPoint)listener.LocalEndpoint).Port;
    }

    private static async Task<string[]> GetErrorCodes(HttpResponseMessage response)
    {
        var body = JsonNode.Parse(await response.Content.ReadAsStringAsync());

        return [.. body!["errors"]!.AsArray().Select(error => error!["code"]!.GetValue<string>())];
    }
}
