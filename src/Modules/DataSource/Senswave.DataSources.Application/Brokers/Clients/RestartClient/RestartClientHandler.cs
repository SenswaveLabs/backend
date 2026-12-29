using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Clients.Proxy;

namespace Senswave.DataSources.Application.Brokers.Clients.RestartClient;

public sealed class RestartClientHandler(
    IBrokerCommandRepository brokerRepository,
    IClientProxy clientProxy,
    ILogger<RestartClientHandler> logger) : ICommandHandler<RestartClientCommand>
{
    public async Task<Result> Handle(RestartClientCommand request, CancellationToken cancellationToken)
    {
        var access = await brokerRepository.GetBroker(request.BrokerId, request.UserId, cancellationToken);

        if (access is null)
        {
            logger.LogWarning("[BrokerId: {BrokerId}] Broker not found.", request.BrokerId);
            return Result.Failure(RestartClientErrors.BrokerNotFound);
        }

        var response = await clientProxy.Restart(request.BrokerId, cancellationToken);

        if (response.IsFailure)
        {
            logger.LogError("[BrokerId: {BrokerId}] Failed to restart client.", request.BrokerId);
            return Result.Failure(RestartClientErrors.FailedToRestartClient, response.Errors);
        }

        logger.LogInformation("[BrokerId: {BrokerId}] Client restarted successfully.", request.BrokerId);
        return Result.Success();
    }
}
