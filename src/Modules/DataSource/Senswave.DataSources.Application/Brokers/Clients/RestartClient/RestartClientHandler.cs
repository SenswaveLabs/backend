using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Clients.Proxy;
using Senswave.Shared.Extensions;

namespace Senswave.DataSources.Application.Brokers.Clients.RestartClient;

public sealed class RestartClientHandler(
    IBrokerRepository brokerRepository,
    IClientProxy clientProxy) 
    : ICommandHandler<RestartClientCommand>
{
    public async Task<IResult> Handle(RestartClientCommand request, CancellationToken cancellationToken)
    {
        var access = await brokerRepository.GetBroker(request.BrokerId, request.UserId, cancellationToken);

        if (access is null)
            return Result.Failure([RestartClientErrors.BrokerNotFound]);

        var response = await clientProxy.Restart(request.BrokerId, cancellationToken);

        if (response.IsFailure)
            return Result.Failure(RestartClientErrors.FailedToRestartClient.ToArray(response.Errors));

        return Result.Success();
    }
}
