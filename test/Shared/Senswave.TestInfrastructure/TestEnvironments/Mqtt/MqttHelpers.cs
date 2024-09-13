using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Formatter;
using Senswave.DataSources.Domain.Brokers.Clients.Entities;

namespace Senswave.TestInfrastructure.TestEnvironments.Mqtt;

public static class MqttHelpers
{
    public static async Task Cleanup(IMqttClient mqttClient, IClient client, CancellationToken cancellationToken)
    {
        var cleanup1 = Cleanup(mqttClient, cancellationToken);
        var cleanup2 = Cleanup(client, cancellationToken);
        await Task.WhenAll(cleanup1, cleanup2);
    }

    public static async Task Cleanup(IMqttClient client, CancellationToken cancellationToken)
    {
        await client.DisconnectAsync(cancellationToken: cancellationToken);
        client.Dispose();
        await Task.Delay(1000, cancellationToken);
    }

    public static async Task Cleanup(IClient client, CancellationToken cancellationToken)
    {
        await client.Stop(cancellationToken);
        client.Dispose();
        await Task.Delay(1000, cancellationToken);
    }
}
