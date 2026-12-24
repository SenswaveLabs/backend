using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.DataSources.BrokerConnection.Extensions;
using Senswave.DataSources.BrokerConnection.Interfaces;
using Senswave.Integration.DataSource.BrokerConnection.ClientState;

namespace Senswave.DataSources.BrokerConnection.Features.GetClientState;

public class ClientStateConsumer(IClientService clientService, ILogger<ClientStateConsumer> logger) : IConsumer<ClientStateRequest>
{
    public async Task Consume(ConsumeContext<ClientStateRequest> context)
    {
        var clientResult = clientService.GetClient(context.Message.BrokerId);

        var response = new ClientStateResponse { ClientState = (int)clientResult.ToClientState() };

        logger.LogInformation("[BrokerId: {brokerId}] Deduced client state: {state}", context.Message.BrokerId, response.ClientState);

        await context.RespondAsync(response);
    }
}
