using Moq;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Senswave.DataSources.BrokerConnection.Clients.Implementations;
using Senswave.DataSources.Domain.Brokers.Brokers.Options;
using MQTTnet;
using Senswave.DataSources.Domain.Brokers.Clients.Options;
using Senswave.DataSources.BrokerConnection.Clients;
using Senswave.DataSources.BrokerConnection.Features.Start;
using Senswave.DataSources.Domain.Brokers.Brokers.Enums;
using Senswave.Abstractions.Messaging.Interfaces;

namespace Senswave.DataSources.UnitTests.Brokers.Clients.ClientFactoryTests;

public class ClientFactoryFixture
{
    private readonly MqttFactory _mqttFactory;
    private readonly Mock<IMessageBus> _messageBusMock;
    private readonly Mock<IOptions<BrokerOptions>> _brokerOptionsMock;
    private readonly Mock<ILogger<ClientFactory>> _loggerMock;
    private readonly Mock<ILogger<BaseClient>> _clientLoggerMock;

    public readonly ClientFactory ClientFactory;

    public ClientFactoryFixture()
    {
        _mqttFactory = new();
        _loggerMock = new();
        _clientLoggerMock = new();
        _messageBusMock = new();
        _brokerOptionsMock = new();

        _brokerOptionsMock
            .Setup(x => x.Value)
            .Returns(new BrokerOptions());

        ClientFactory = new ClientFactory(
            _messageBusMock.Object,
            _brokerOptionsMock.Object,
            _loggerMock.Object,
            _clientLoggerMock.Object,
            _mqttFactory);
    }

    #region Privates

    public StartClientModel BaseClientModel(BrokerProtocolVersion brokerProtocolVersion) => new()
    {
        BrokerId = Guid.NewGuid(),
        SessionId = Guid.NewGuid(),

        Server = "localhost",
        ClientName = "TestClient",
        Port = 1883,
        UseTls = false,

        ProtocolVersion = brokerProtocolVersion,
        Password = "MqttPassword",
        Username = "MqttUsername",

        Subscribtions = new List<string> { "test" }
    };

    #endregion
}
