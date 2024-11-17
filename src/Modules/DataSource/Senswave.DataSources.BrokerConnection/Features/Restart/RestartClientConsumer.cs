using MassTransit;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.Integration.DataSource.BrokerConnection.Restart;
using Senswave.Integration.Shared;

namespace Senswave.DataSources.BrokerConnection.Features.Restart;

public class RestartClientConsumer(IClientService clientService) : IConsumer<RestartClientRequest>
{
    public async Task Consume(ConsumeContext<RestartClientRequest> context)
    {
        var restart = await clientService.RestartClient(context.Message.BrokerId, context.CancellationToken);

        var response = new RestartClientResponse
        {
            StatusCode = restart.IsSuccess ? InternalRequestStatus.Success : InternalRequestStatus.Failure,
            Error = (Error)(restart.IsSuccess ? Error.None : restart.Errors[0])
        };

        await context.RespondAsync(response);
    }
}
