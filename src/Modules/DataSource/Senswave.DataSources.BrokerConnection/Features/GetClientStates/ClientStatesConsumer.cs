using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.DataSources.BrokerConnection.Extensions;
using Senswave.DataSources.BrokerConnection.Interfaces;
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
                ClientState = (int)clientService.GetClient(brokerId).ToClientState()
            })
            .ToList();

        logger.LogInformation("Deduced states of {Count} clients.", clients.Count);

        await context.RespondAsync(new ClientStatesResponse { Clients = clients });
    }
}
