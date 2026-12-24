using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Domain.Brokers.Clients.Entities;
using Senswave.DataSources.Domain.Brokers.Clients.Enums;

namespace Senswave.DataSources.BrokerConnection.Extensions;

internal static class ClientStateExtensions
{
    public static ClientState ToClientState(this Result<IClient> client)
    {
        if (client.IsFailure)
            return ClientState.NotStarted;

        if (client.Data.IsConnected)
            return ClientState.Working;

        return client.Data.Remove ? ClientState.Stopped : ClientState.Restarting;
    }
}
