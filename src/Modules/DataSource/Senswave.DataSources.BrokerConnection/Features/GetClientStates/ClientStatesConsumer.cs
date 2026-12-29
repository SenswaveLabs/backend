using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.BrokerConnection.Interfaces;
using Senswave.DataSources.Domain.Brokers.Clients.Entities;
using Senswave.DataSources.Domain.Brokers.Clients.Enums;
using Senswave.Integration.DataSource.BrokerConnection.ClientStates;

namespace Senswave.DataSources.BrokerConnection.Features.GetClientStates;

public class ClientStatesConsumer(IClientService clientService, ILogger<ClientStatesConsumer> logger) : IConsumer<ClientStatesRequest>
{
    public async Task Consume(ConsumeContext<ClientStatesRequest> context)
    {
        var clients = context.Message.BrokerIds
            .Select(brokerId => new ClientStateItem
            {
                BrokerId = brokerId,
                ClientState = (int)ToClientState(clientService.GetClient(brokerId))
            })
            .ToList();

        logger.LogInformation("[Count: {Count}] Deduced states of clients.", clients.Count);

        await context.RespondAsync(new ClientStatesResponse { Clients = clients });
    }

    private static ClientState ToClientState(Result<IClient> client)
    {
        if (client.IsFailure)
            return ClientState.NotStarted;

        if (client.Data.IsConnected)
            return ClientState.Working;

        return client.Data.Remove ? ClientState.Stopped : ClientState.Restarting;
    }
}
