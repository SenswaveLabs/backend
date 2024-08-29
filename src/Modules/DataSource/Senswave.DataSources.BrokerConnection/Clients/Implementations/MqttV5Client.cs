using MQTTnet.Client;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.Domain.Brokers.Clients.Options;
using MQTTnet;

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
    #region Protected

    protected override MqttClientSubscribeOptions BuildSubscribtion(string topic)
    {
        var topicFilter = new MqttTopicFilterBuilder()
            .WithTopic(topic)
            .WithNoLocal(true)
            .Build();

        return new MqttClientSubscribeOptionsBuilder()
            .WithTopicFilter(topicFilter)
            .Build();
    }

    #endregion
}