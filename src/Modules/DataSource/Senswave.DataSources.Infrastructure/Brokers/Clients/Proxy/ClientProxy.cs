using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Extensions;
using Senswave.DataSources.Domain.Brokers.Clients.Enums;
using Senswave.DataSources.Domain.Brokers.Clients.Proxy;
using Senswave.Integration.DataSource.BrokerConnection.ClientExists;
using Senswave.Integration.DataSource.BrokerConnection.ClientStates;
using Senswave.Integration.DataSource.BrokerConnection.PublishMessage;
using Senswave.Integration.DataSource.BrokerConnection.Restart;
using Senswave.Integration.DataSource.BrokerConnection.Start;
using Senswave.Integration.DataSource.BrokerConnection.Stop;

namespace Senswave.DataSources.Infrastructure.Brokers.Clients.Proxy;

internal sealed class ClientProxy(
    IRequestClient<ClientExistsRequest> clientExistsRequestClient,
    IRequestClient<StopClientRequest> stopRequestClient,
    IRequestClient<StartClientRequest> startRequestClient,
    IRequestClient<RestartClientRequest> restartRequestClient,
    IRequestClient<ClientStatesRequest> clientStatesRequestClient,
    IRequestClient<PublishMessageRequest> publishMessageRequestClient,
    ILogger<ClientProxy> logger)
    : IClientProxy
{
    public async Task<Result> PublishMessage(Guid brokerId, string payload, string topic, CancellationToken cancellationToken)
    {
        var request = new PublishMessageRequest
        {
            BrokerId = brokerId,
            Topic = topic,
            Payload = payload
        };

        var response = await publishMessageRequestClient.GetResponse<PublishMessageResponse>(request, cancellationToken);

        if (response.Message.IsSuccess)
        {
            logger.LogInformation("[BrokerId: {BrokerId}] [Topic: {Topic}] Message published successfully to topic.", brokerId, topic);
            return Result.Success();
        }

        logger.LogError("[BrokerId: {BrokerId}] [Topic: {Topic}] [Error: {Error}] Failed to publish message to topic.", brokerId, topic, response.Message.Error);
        return Result.Failure([]);
    }

    public async Task<Result<ClientState>> ClientState(Guid brokerId, CancellationToken cancellationToken)
    {
        var states = await ClientStates([brokerId], cancellationToken);

        return states.IsSuccess
            ? Result<ClientState>.Success(states.Data[brokerId])
            : Result<ClientState>.Failure(states.Errors);
    }

    public async Task<Result<IReadOnlyDictionary<Guid, ClientState>>> ClientStates(IReadOnlyCollection<Guid> brokerIds, CancellationToken cancellationToken)
    {
        var request = new ClientStatesRequest
        {
            BrokerIds = [.. brokerIds],
        };

        var response = await clientStatesRequestClient.GetResponse<ClientStatesResponse>(request, cancellationToken);

        if (response.Message.IsSuccess)
        {
            logger.LogInformation("[Count: {Count}] Client states of brokers retrieved successfully.", brokerIds.Count);
            return Result<IReadOnlyDictionary<Guid, ClientState>>.Success(
                response.Message.Clients.ToDictionary(x => x.BrokerId, x => (ClientState)x.ClientState));
        }

        logger.LogError("[Count: {Count}] [Error: {Error}] Failed to retrieve client states of brokers.", brokerIds.Count, response.Message.Error);
        return Result<IReadOnlyDictionary<Guid, ClientState>>.Failure(response.Message.Error);
    }

    public async Task<Result> ClientExists(Guid brokerId, CancellationToken cancellationToken)
    {
        var request = new ClientExistsRequest
        {
            BrokerId = brokerId,
        };

        var response = await clientExistsRequestClient.GetResponse<ClientExistsResponse>(request, cancellationToken);

        if (response.Message.IsSuccess)
        {
            logger.LogInformation("[BrokerId: {BrokerId}] Client exists.", brokerId);
            return Result.Success();
        }

        logger.LogWarning("[BrokerId: {BrokerId}] Client does not exist.", brokerId);
        return Result.Failure([]);
    }

    public async Task<Result> Restart(Guid brokerId, CancellationToken cancellationToken)
    {
        var request = new RestartClientRequest
        {
            BrokerId = brokerId
        };

        var response = await restartRequestClient.GetResponse<RestartClientResponse>(request, cancellationToken);

        if (response.Message.IsSuccess)
        {
            logger.LogInformation("[BrokerId: {BrokerId}] Client restarted successfully.", brokerId);
            return Result.Success();
        }

        logger.LogError("[BrokerId: {BrokerId}] [Error: {Error}] Failed to restart client.", brokerId, response.Message.Error);
        return Result.Failure(response.Message.Error);
    }

    public async Task<Result> Start(Broker broker, Guid sessionId, string username, string password, CancellationToken cancellationToken)
    {
        var request = new StartClientRequest()
        {
            BrokerId = broker.Id,
            SessionId = sessionId,

            Server = broker.BrokerInfo.Url,
            ClientName = broker.BrokerInfo.ClientName,
            Port = broker.BrokerInfo.Port,
            Protocol = broker.BrokerInfo.ProtocolVersion.FromProtocol(),
            UseTls = broker.BrokerInfo.UseTls,

            Subscribtions = broker.Subscribtions.Select(x => x.Topic).ToList(),

            Username = username,
            Password = password
        };

        var response = await startRequestClient.GetResponse<StartClientResponse>(request, cancellationToken);

        if (response.Message.IsSuccess)
        {
            logger.LogInformation("[BrokerId: {BrokerId}] [SessionId: {SessionId}] Client started successfully.", broker.Id, sessionId);
            return Result.Success();
        }

        logger.LogError("[BrokerId: {BrokerId}] [Error: {Error}] Failed to start client.", broker.Id, response.Message.Error);
        return Result.Failure([]);
    }

    public async Task<Result<Guid>> Stop(Guid brokerId, CancellationToken cancellationToken)
    {
        var request = new StopClientRequest()
        {
            BrokerId = brokerId
        };

        var response = await stopRequestClient.GetResponse<StopClientResponse>(request, cancellationToken);

        if (response.Message.IsSuccess)
        {
            logger.LogInformation("[BrokerId: {BrokerId}] [SessionId: {SessionId}] Client stopped successfully.", brokerId, response.Message.SessionId);
            return Result<Guid>.Success(response.Message.SessionId);
        }

        logger.LogError("[BrokerId: {BrokerId}] [Error: {Error}] Failed to stop client.", brokerId, response.Message.Error);
        return Result<Guid>.Failure([]);
    }
}
