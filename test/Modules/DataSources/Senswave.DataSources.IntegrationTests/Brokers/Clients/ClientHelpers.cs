using MQTTnet.Client;
using Senswave.DataSources.Domain.Brokers.Clients.Entities;

namespace Senswave.DataSources.IntegrationTests.Brokers.Clients;

internal class ClientHelpers
{
    internal static async Task Cleanup(IMqttClient client, CancellationToken cancellationToken)
    {
        await client.DisconnectAsync(cancellationToken: cancellationToken);
        client.Dispose();
        await Task.Delay(1000, cancellationToken);
    }

    internal static async Task Cleanup(IClient client, CancellationToken cancellationToken)
    {
        await client.Stop(cancellationToken);
        client.Dispose();
        await Task.Delay(1000, cancellationToken);
    }
}
