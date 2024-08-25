using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MQTTnet.Client;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.Domain.Brokers.Clients.Options;

namespace Senswave.DataSources.BrokerConnection.Clients.Implementations;

public class MqttV5Client(
        Guid brokerId,
        Guid sessionId,
        IList<string> subscribtions,
        IMqttClient client,
        MqttClientOptionsBuilder optionsBuilder,
        IMessageBus messageBus,
        ILogger<BaseClient> logger,
        ClientOptions options)
    : BaseClient(brokerId, sessionId, subscribtions, client, optionsBuilder, messageBus, logger, options)
{
}