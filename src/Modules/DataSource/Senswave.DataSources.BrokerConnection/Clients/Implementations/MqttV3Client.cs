using Microsoft.Extensions.Logging;
using MQTTnet;
using MQTTnet.Client;
using Senswave.Abstractions.Messaging;

namespace Senswave.DataSources.BrokerConnection.Clients.Implementations;

public class MqttV3Client(Guid brokerId, Guid sessionId, MqttFactory factory, MqttClientOptionsBuilder optionsBuilder, IMessageBus messageBus, ILogger<BaseClient> logger, IList<string> subscribtions)
    : ThreadSaveClient(brokerId, sessionId, factory, optionsBuilder, messageBus, logger, subscribtions)
{
    protected override async Task OnReceived(MqttApplicationMessageReceivedEventArgs args)
    {
        var payloadLength = args.ApplicationMessage.PayloadSegment.Count;

        if (payloadLength > 1024 * 4)
            return;

        await base.OnReceived(args);
    }
}
