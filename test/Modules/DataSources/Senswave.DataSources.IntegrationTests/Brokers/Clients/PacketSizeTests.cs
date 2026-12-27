using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using MQTTnet;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.BrokerConnection.Clients;
using Senswave.DataSources.BrokerConnection.Factories;
using Senswave.DataSources.BrokerConnection.Features.Start;
using Senswave.DataSources.BrokerConnection.RateLimiters;
using Senswave.DataSources.BrokerConnection.RateLimiters.Message;
using Senswave.DataSources.Domain.Brokers.Brokers.Enums;
using Senswave.DataSources.Domain.Brokers.Brokers.Options;
using Senswave.DataSources.Domain.Brokers.Clients.Entities;
using Senswave.DataSources.Domain.Brokers.Clients.Options;
using Senswave.DataSources.Domain.Diagnostics;
using Senswave.Integration.DataSource.BrokerConnection.Events;
using Senswave.Integration.DataSource.BrokerConnection.Logging;
using Senswave.TestInfrastructure.Helpers;
using System.Buffers.Binary;
using System.Collections.Concurrent;
using Xunit;

namespace Senswave.DataSources.IntegrationTests.Brokers.Clients;

[Collection("Base Integration Tests Collection")]
[Trait("Collection", "MqttIntegrationTests")]
public class PacketSizeTests
{
    private const int MessageLimit = 1024;
    private const int PacketLimit = 16 * 1024;
    private const int DeclaredLength = 64 * 1024 * 1024;
    private const int AllowedAllocation = 16 * 1024 * 1024;
    private const int ReconnectAttempts = 5;
    private const byte MaximumPacketSizeProperty = 0x27;
    private const string Topic = "home/lamp";

    private readonly ConcurrentQueue<object> _published = new();
    private readonly ClientFactory _clientFactory;

    public PacketSizeTests()
    {
        var bus = new Mock<IMessageBus>();
        bus.Setup(x => x.Publish(It.IsAny<object>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((message, _) => _published.Enqueue(message));

        var rateLimiterOptions = new Mock<IOptionsMonitor<RateLimitersOptions>>();
        rateLimiterOptions.Setup(x => x.CurrentValue).Returns(new RateLimitersOptions
        {
            MessageRateLimiter = new MessageRateLimiterOptions { TokenLimit = 100, KeepTokenSeconds = 60 }
        });

        var clientOptions = new ClientOptions
        {
            MaximalSizeOfMessageInBytes = MessageLimit,
            MaximalSizeOfPacketInBytes = PacketLimit,
            ReconnectMilisecondSpanBetweenAttempts = 50,
            ReconnectAttempts = ReconnectAttempts
        };

        _clientFactory = new ClientFactory(
            bus.Object,
            Mock.Of<IDataSourcesActivityProvider>(),
            Options.Create(new BrokerOptions { Client = clientOptions }),
            rateLimiterOptions.Object,
            NullLogger<ClientFactory>.Instance,
            NullLogger<BaseClient>.Instance,
            NullLogger<MessageRateLimiter>.Instance,
            new MqttFactory(),
            LocalBrokerAdapterFactory.Create(clientOptions),
            TimeProvider.System);
    }

    [Theory]
    [InlineData(BrokerProtocolVersion.MqttV5)]
    [InlineData(BrokerProtocolVersion.MqttV311)]
    [InlineData(BrokerProtocolVersion.MqttV310)]
    public async Task TooLargePacketStopsClientWithoutAllocationOrReconnect(BrokerProtocolVersion version)
    {
        // Arrange
        await using var broker = new FakeBroker(version == BrokerProtocolVersion.MqttV5)
        {
            AfterSubAck = FakeBroker.DeclarePublish(DeclaredLength)
        };
        var client = CreateClient(version, broker.Port);
        var allocatedBefore = GC.GetTotalAllocatedBytes(true);

        // Act
        await client.Start("user", "password", CancellationToken.None);
        await Wait.Until(() => client.Remove && _published.OfType<DisconnectedLog>().Any(), "The client did not stop.");

        // Assert
        var allocated = GC.GetTotalAllocatedBytes(true) - allocatedBefore;
        Assert.True(allocated < AllowedAllocation, $"Allocated {allocated} bytes.");
        Assert.False(client.IsConnected);
        Assert.Equal(1, broker.Connections);

        var last = Assert.IsType<DisconnectedLog>(_published.Last());
        Assert.Contains($"larger than {PacketLimit} bytes", last.Reason);
        Assert.Empty(_published.OfType<ReconnectingLog>());

        client.Dispose();
    }

    [Theory]
    [InlineData(BrokerProtocolVersion.MqttV5)]
    [InlineData(BrokerProtocolVersion.MqttV311)]
    public async Task TooLargePacketInsteadOfConnAckFailsStart(BrokerProtocolVersion version)
    {
        // Arrange
        await using var broker = new FakeBroker(version == BrokerProtocolVersion.MqttV5)
        {
            InsteadOfConnAck = FakeBroker.DeclarePublish(DeclaredLength)
        };
        var client = CreateClient(version, broker.Port);
        var allocatedBefore = GC.GetTotalAllocatedBytes(true);

        // Act
        var result = await client.Start("user", "password", CancellationToken.None);
        await Wait.Until(() => client.Remove, "The client did not stop.");

        // Assert
        var allocated = GC.GetTotalAllocatedBytes(true) - allocatedBefore;
        Assert.True(allocated < AllowedAllocation, $"Allocated {allocated} bytes.");
        Assert.True(result.IsFailure);
        Assert.Equal(1, broker.Connections);

        client.Dispose();
    }

    [Theory]
    [InlineData(BrokerProtocolVersion.MqttV5)]
    [InlineData(BrokerProtocolVersion.MqttV311)]
    public async Task TooLargePacketDuringReconnectEndsReconnecting(BrokerProtocolVersion version)
    {
        // Arrange
        await using var broker = new FakeBroker(version == BrokerProtocolVersion.MqttV5);
        var client = CreateClient(version, broker.Port);
        await client.Start("user", "password", CancellationToken.None);
        broker.InsteadOfConnAck = FakeBroker.DeclarePublish(DeclaredLength);

        // Act
        broker.CloseConnection();
        await Wait.Until(() => client.Remove && _published.OfType<DisconnectedLog>().Any(), "The client did not stop.");

        // Assert
        var disconnected = Assert.Single(_published.OfType<DisconnectedLog>());
        Assert.Contains($"larger than {PacketLimit} bytes", disconnected.Reason);
        Assert.InRange(broker.Connections, 2, ReconnectAttempts);

        client.Dispose();
    }

    [Theory]
    [InlineData(BrokerProtocolVersion.MqttV5)]
    [InlineData(BrokerProtocolVersion.MqttV311)]
    public async Task ManualRestartWorksAfterTooLargePacket(BrokerProtocolVersion version)
    {
        // Arrange
        await using var broker = new FakeBroker(version == BrokerProtocolVersion.MqttV5)
        {
            AfterSubAck = FakeBroker.DeclarePublish(DeclaredLength)
        };
        var client = CreateClient(version, broker.Port);
        await client.Start("user", "password", CancellationToken.None);
        await Wait.Until(() => client.Remove, "The client did not stop.");
        broker.AfterSubAck = [];

        // Act
        var result = await client.Restart(CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(client.IsConnected);
        Assert.False(client.Remove);

        client.Dispose();
    }

    [Theory]
    [InlineData(BrokerProtocolVersion.MqttV5)]
    [InlineData(BrokerProtocolVersion.MqttV311)]
    [InlineData(BrokerProtocolVersion.MqttV310)]
    public async Task TooLongMessageIsIgnoredAndConnectionStays(BrokerProtocolVersion version)
    {
        // Arrange
        await using var broker = new FakeBroker(version == BrokerProtocolVersion.MqttV5);
        broker.AfterSubAck = [.. broker.Publish(Topic, MessageLimit + 1), .. broker.Publish(Topic, MessageLimit)];
        var client = CreateClient(version, broker.Port);

        // Act
        await client.Start("user", "password", CancellationToken.None);
        await Wait.Until(() => _published.OfType<MessageReceivedEvent>().Any(), "The message was not received.");

        // Assert
        var received = Assert.Single(_published.OfType<MessageReceivedEvent>());
        Assert.Equal(MessageLimit, received.Payload.Length);
        Assert.True(client.IsConnected);
        Assert.Equal(1, broker.Connections);

        client.Dispose();
    }

    [Fact]
    public async Task MqttV5ClientTellsBrokerThePacketLimit()
    {
        // Arrange
        await using var broker = new FakeBroker(isV5: true);
        var client = CreateClient(BrokerProtocolVersion.MqttV5, broker.Port);
        byte[] maximumPacketSize = [MaximumPacketSizeProperty, 0, 0, 0, 0];
        BinaryPrimitives.WriteInt32BigEndian(maximumPacketSize.AsSpan(1), PacketLimit);

        // Act
        await client.Start("user", "password", CancellationToken.None);

        // Assert
        Assert.True(broker.ReceivedConnect.AsSpan().IndexOf(maximumPacketSize) >= 0, "The packet limit was not sent.");

        client.Dispose();
    }

    private IClient CreateClient(BrokerProtocolVersion version, int port) => _clientFactory.Create(new StartClientModel
    {
        BrokerId = Guid.NewGuid(),
        SessionId = Guid.NewGuid(),
        Server = "127.0.0.1",
        ClientName = $"TestClient{Guid.NewGuid()}",
        Port = port,
        UseTls = false,
        ProtocolVersion = version,
        Username = "user",
        Password = "password",
        Subscribtions = [Topic]
    }).Data;
}
