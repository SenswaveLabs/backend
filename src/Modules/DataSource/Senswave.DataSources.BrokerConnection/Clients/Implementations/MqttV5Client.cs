using Microsoft.Extensions.Logging;
using MQTTnet;
using MQTTnet.Client;
using Senswave.Abstractions.Messaging;

namespace Senswave.DataSources.BrokerConnection.Clients.Implementations;

public class MqttV5Client(Guid brokerId, Guid sessionId, MqttFactory factory, MqttClientOptionsBuilder optionsBuilder, IMessageBus messageBus, ILogger<BaseClient> logger, IList<string> subscribtions) : ThreadSaveClient(brokerId, sessionId, factory, optionsBuilder, messageBus, logger, subscribtions)
{
}
