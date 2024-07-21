using Microsoft.Extensions.Logging;
using MQTTnet;
using MQTTnet.Client;
using Senswave.Abstractions.Messaging;

namespace Senswave.DataSources.BrokerConnection.Clients.Implementations;

public class ThreadSaveClient(Guid brokerId, 
    Guid sessionId, 
    MqttFactory factory, 
    MqttClientOptionsBuilder optionsBuilder, 
    IMessageBus messageBus, 
    ILogger<BaseClient> logger, 
    IList<string> subscribtions)
    : BaseClient(brokerId, sessionId, factory, optionsBuilder, messageBus, logger, subscribtions)
{
    //TODO: Wait for concurrency errors and solve problems
}
