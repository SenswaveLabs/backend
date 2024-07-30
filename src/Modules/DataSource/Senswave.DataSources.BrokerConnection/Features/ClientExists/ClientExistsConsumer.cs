using MassTransit;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.Integration.DataSource.BrokerConnection.ClientExists;
using Senswave.Integration.Shared;

namespace Senswave.DataSources.BrokerConnection.Features.ClientExists;

public class ClientExistsConsumer(IClientService clientService) : IConsumer<ClientExistsRequest>
{
    #region Message

    public static ClientExistsResponse ClientExist => new()
    {
        ClientExists = true,
        StatusCode = InternalRequestStatus.Success
    };

    public static ClientExistsResponse ClientDoesNotExist => new()
    {
        ClientExists = false,
        StatusCode = InternalRequestStatus.Success
    };

    #endregion

    public async Task Consume(ConsumeContext<ClientExistsRequest> context)
    {
        var client = clientService.GetClient(context.Message.BrokerId);

        var response = client.IsSuccess ? ClientExist : ClientDoesNotExist;

        await context.RespondAsync(response);
    }
}
