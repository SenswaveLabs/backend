using MassTransit;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.Restart;

namespace Senswave.DataSources.Application.Brokers.Clients.RestartClient;

public sealed class RestartClientHandler(
    IBrokerRepository brokerRepository,
    IRequestClient<RestartClientRequest> requestClient) 
    : ICommandHandler<RestartClientCommand>
{
    public async Task<IResult> Handle(RestartClientCommand request, CancellationToken cancellationToken)
    {
        var access = await brokerRepository.GetBroker(request.BrokerId, request.UserId, cancellationToken);

        if (access is null)
            return Result.Failure([RestartClientErrors.BrokerNotFound]);

        var response = await requestClient.GetResponse<RestartClientResponse>(new RestartClientRequest { BrokerId = request.BrokerId });

        if (response.Message.IsFailure)
        {
            return Result.Failure([RestartClientErrors.FailedToRestartClient, response.Message.Error]);
        }

        return Result.Success();
    }
}
