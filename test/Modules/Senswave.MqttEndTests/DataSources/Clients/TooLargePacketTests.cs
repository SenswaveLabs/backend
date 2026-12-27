using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MQTTnet;
using MQTTnet.Protocol;
using Senswave.DataSources.BrokerConnection.Interfaces;
using Senswave.DataSources.Domain.Brokers.Brokers.Enums;
using Senswave.DataSources.Domain.Brokers.Clients.Options;
using Senswave.DataSources.Domain.Brokers.Sessions.Enums;
using Senswave.DataSources.Infrastructure;
using Senswave.TestInfrastructure.Helpers;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using Senswave.TestInfrastructure.TestSetup.Models;
using Senswave.TestInfrastructure.TestSetup.Models.Common;
using System.Text.Json.Nodes;

namespace Senswave.MqttEndTests.DataSources.Clients;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class TooLargePacketTests(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    [Fact]
    public async Task TooLargeRetainedMessageStopsClientAndIsExplainedInSessionLog()
    {
        // Arrange
        var packetLimit = new ClientOptions().MaximalSizeOfPacketInBytes;
        var topic = $"test/{Guid.NewGuid()}";
        await PublishRetained(topic, new byte[packetLimit + 1]);

        var client = CreateClient();
        await AuthorizeClientAsUser(client);
        var brokerId = await PostMqttV311Broker(client);
        await StartBrokerClient(client, brokerId);

        // Act
        var response = await client.PostAsync(
            Paths.SubscribtionsPath(brokerId),
            RequestFactory.CreatePostSubscribtionRequest(topic).Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var reason = await WaitForDisconnectReason(brokerId);
        Assert.Contains($"larger than {packetLimit} bytes", reason);

        var brokerClient = Services.GetRequiredService<IClientService>().GetClient(brokerId);
        Assert.False(brokerClient.IsSuccess && brokerClient.Data!.IsConnected);

        // Cleanup
        await StopBrokerClientInternal(brokerId);
        await PublishRetained(topic, []);
    }

    private async Task PublishRetained(string topic, byte[] payload)
    {
        var publisher = await StartSepareateBrokerClient();

        await publisher.PublishAsync(new MqttApplicationMessageBuilder()
            .WithTopic(topic)
            .WithPayload(payload)
            .WithRetainFlag()
            .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
            .Build());

        await MqttHelpers.Cleanup(publisher);
    }

    // An MQTT 5 client tells the broker its packet limit, and Mosquitto then drops larger messages itself.
    // MQTT 3 has no such setting, so the large packet reaches the client.
    private async Task<Guid> PostMqttV311Broker(HttpClient client)
    {
        await DeleteBroker();

        var response = await client.PostAsync(Paths.BrokersPath, RequestFactory.CreatePostBrokerRequest(
            name: Guid.NewGuid().ToString(),
            clientName: Guid.NewGuid().ToString(),
            url: MqttFixture.Hostname,
            port: MqttFixture.Port,
            protocolVersion: nameof(BrokerProtocolVersion.MqttV311),
            useTls: MqttFixture.UseTls,
            password: MqttFixture.Password,
            username: MqttFixture.Username).Serialize());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        return JsonSerializer.Deserialize<IdResponse>(await response.Content.ReadAsStringAsync())!.Id;
    }

    private Task<string> WaitForDisconnectReason(Guid brokerId)
        => Wait.For(async cancellationToken =>
        {
            using var scope = Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<DataSourcesContext>();

            var data = await context.Sessions
                .Where(session => session.BrokerId == brokerId)
                .SelectMany(session => session.Logs)
                .Where(log => log.Type == SessionEventType.Disconnected)
                .Select(log => log.Data)
                .FirstOrDefaultAsync(cancellationToken);

            return data is null ? null : JsonNode.Parse(data)!["Reason"]!.GetValue<string>();
        }, $"a disconnected entry in the session log of broker {brokerId}");
}
