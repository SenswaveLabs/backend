using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Clients.Proxy;
using Senswave.DataSources.Domain.Brokers.Sessions.Repositories;
using Senswave.DataSources.Domain.Brokers.Sessions.Services;
using Senswave.Integration.DataSource.BrokerConnection.ClientExists;
using Senswave.Integration.DataSource.BrokerConnection.Stop;

namespace Senswave.DataSources.Application.Brokers.Clients.StopClient;

internal sealed class StopClientHandler(
    IClientProxy clientProxy,
    ISessionCommandRepository sessionRepository,
    IBrokerCommandRepository brokerRepository,
    ISessionEventsPublisher sessionEvents,
    ILogger<StopClientHandler> logger)
    : ICommandHandler<StopClientCommand>
{
    public async Task<Result> Handle(StopClientCommand request, CancellationToken cancellationToken)
    {
        var broker = await brokerRepository.GetBroker(request.BrokerId, request.UserId, cancellationToken);

        if (broker is null)
        {
            logger.LogWarning("[UserId: {UserId}] [BrokerId: {BrokerId}] Broker not found.", request.UserId, request.BrokerId);
            return Result.Failure(StartClientErrors.BrokerNotFound);
        }

        var clientExists = await clientProxy.ClientExists(request.BrokerId, cancellationToken);

        if (clientExists.IsFailure)
        {
            logger.LogWarning("[UserId: {UserId}] [BrokerId: {BrokerId}] Client does not exist or is not running.", request.UserId, request.BrokerId);
            return Result.Failure(StartClientErrors.ClientIsNotRunning);
        }

        var response = await clientProxy.Stop(request.BrokerId, cancellationToken);

        if (response.IsFailure)
        {
            logger.LogError("[UserId: {UserId}] [BrokerId: {BrokerId}] Failed to stop client.",
                request.UserId, request.BrokerId);
            return Result.Failure(StartClientErrors.FailedToStopClient);
        }

        var finishSessionResult = await sessionRepository.FinishSession(response.Data, cancellationToken);

        if (finishSessionResult)
            await sessionEvents.PublishFinished(broker, [response.Data], cancellationToken);

        logger.LogInformation("[UserId: {UserId}] [BrokerId: {BrokerId}] Client stopped successfully.", request.UserId, request.BrokerId);
        return Result.Success();
    }

    #region Messages

    public static ClientExistsRequest ClientExists(Guid brokerId) => new()
    {
        BrokerId = brokerId,
    };

    public static StopClientRequest StopClient(Guid brokerId) => new()
    {
        BrokerId = brokerId
    };

    #endregion
}
