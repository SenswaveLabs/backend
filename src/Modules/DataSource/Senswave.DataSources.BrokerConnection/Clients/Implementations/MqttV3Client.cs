using Microsoft.Extensions.Logging;
using MQTTnet.Client;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.Domain.Brokers.Clients.Options;

namespace Senswave.DataSources.BrokerConnection.Clients.Implementations;

public class MqttV3Client(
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
    protected override async Task OnReceived(MqttApplicationMessageReceivedEventArgs args)
    {
        var payloadLength = args.ApplicationMessage.PayloadSegment.Count;

        if (payloadLength > _options.MaximalSizeOfMessageInBytes)
        {
            _logger.LogWarning("[BrokerId: {brokerId}] [SessionId: {sessionId}] [Topic: {topic}] Message is too long ignoring message.");
            return;
        }

        await base.OnReceived(args);
    }
}
