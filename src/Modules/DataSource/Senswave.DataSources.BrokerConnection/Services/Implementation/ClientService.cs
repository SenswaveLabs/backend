using MediatR;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.BrokerConnection.Factories;
using Senswave.DataSources.BrokerConnection.Features.Start;
using Senswave.DataSources.BrokerConnection.Features.Terminate;
using Senswave.DataSources.Domain.Brokers.Clients.Entities;
using System.Collections.Concurrent;

namespace Senswave.DataSources.BrokerConnection.Services.Implementation;

public class ClientService(ILogger<ClientService> logger,
    IMediator mediator,
    ClientFactory clientFactory) : IClientService, IDisposable
{
    #region Errors

    private static Error ConnectionAlreadyExists => Error.Failure("ConnectionAlreadyExists");
    private static Error FailedToStartConnection => Error.Failure("FailedToStartConnection");

    private static Error ClientNotFound => Error.NotFound("ClientDoesNotExist");
    #endregion

    private readonly IDisposable _loggerScope = logger.BeginScope("[Client Service]")!;

    private readonly ConcurrentDictionary<Guid, IClient> _clients = new();

    public async Task<Result> StartClient(StartClientModel model, CancellationToken cancellationToken)
    {
        if (_clients.ContainsKey(model.BrokerId))
        {
            logger.LogWarning("[BrokerId: {brokerId}][SessionId: {sessionId}] Broker client already exists.", 
                model.BrokerId, 
                model.SessionId);

            return Result.Failure([ConnectionAlreadyExists]);
        }

        var result = clientFactory.Create(model);

        if (result.IsFailure)
            return result;

        var client = result.Data;

        var startResult = await client.Start(model.Username, model.Password, cancellationToken);

        if (startResult.IsFailure)
        {
            TerminateClient(client);
            return startResult;
        }

        client.AllowReconnecting = true;

        var isAdded = _clients.TryAdd(model.BrokerId, client);

        logger.LogDebug("[BrokerId: {brokerId}][SessionId: {sessionId}] Client starting and adding to collection.",
            model.BrokerId,
            model.SessionId);

        if (isAdded)
            return Result.Success();

        logger.LogError("[BrokerId: {brokerId}][SessionId: {sessionId}] Connection with was not added to connection list.",
            model.BrokerId,
            model.SessionId);

        TerminateClient(client);
        
        return Result.Failure([FailedToStartConnection]);
    }

    public Result<Guid> StopClient(Guid brokerId)
    {
        //Possible problematic situation with Client cleanup
        // - client disconnected
        // - user clicks restart (start)
        // - in mentime client is being removed by clenaup
        // - start will return succes but right after client will be stopped and removed.
        // Some kind of deadlock if first client will be stopped and then right after started again?
        // Trick Is Used that after 60 seconds client is stopped again.

        if (!_clients.TryRemove(brokerId, out var client))
        {
            logger.LogWarning("[BrokerId: {brokerId}] Broker client does not exists.", brokerId);
            return Result<Guid>.Failure([ClientNotFound]);
        }

        TerminateClient(client);

        return Result<Guid>.Success(client.SessionId);
    }

    public async Task<Result> RestartClient(Guid brokerId, CancellationToken cancellationToken)
    {
        if (!_clients.TryGetValue(brokerId, out var client))
        {
            logger.LogWarning("[BrokerId: {brokerId}] Broker client does not exists.", brokerId);
            return Result.Failure([ClientNotFound]);
        }

        var restart = await client.Restart(cancellationToken);

        return restart;
    }

    public async Task<Result> PublishToClient(Guid brokerId, string topic, string payload, CancellationToken cancellationToken)
    {
        if (!_clients.TryGetValue(brokerId, out var client))
        {
            logger.LogWarning("[BrokerId: {brokerId}] Broker client does not exists.", brokerId);
            return Result.Failure([ClientNotFound]);
        }

        return await client.Publish(topic, payload, cancellationToken);
    }

    public async Task<Result> SubscribeTopicForClient(Guid brokerId, string topic, CancellationToken cancellationToken)
    {
        if (!_clients.TryGetValue(brokerId, out var client))
        {
            logger.LogWarning("[BrokerId: {brokerId}] Broker client does not exists.", brokerId);
            return Result.Failure([ClientNotFound]);
        }

        return await client.Subscribe(topic, cancellationToken);
    }

    public async Task<Result> UnsubscribeTopicFromClient(Guid brokerId, string topic, CancellationToken cancellationToken)
    {
        if (!_clients.TryGetValue(brokerId, out var client))
        {
            logger.LogWarning("[BrokerId: {brokerId}] Broker client does not exists.", brokerId);
            return Result.Failure([ClientNotFound]);
        }

        return await client.Unsubscribe(topic, cancellationToken);
    }

    public Result<IClient> GetClient(Guid brokerId)
    {
        if (!_clients.TryGetValue(brokerId, out var client))
        {
            logger.LogWarning("[BrokerId: {brokerId}] Broker client does not exists.", brokerId);
            return Result<IClient>.Failure([ClientNotFound]);
        }

        return Result<IClient>.Success(client);
    }

    public Result<List<Guid>> GetClientIds()
    {
        var clients = _clients.Keys.ToList();

        return Result<List<Guid>>.Success(clients);
    }

    #region Events

    private void TerminateClient(IClient client)
    {
        mediator.Publish(new TerminateEvent
        {
            Client = client,
        });
    }

    #endregion

    #region IDisposable

    public void Dispose()
    {
        _loggerScope.Dispose();

        foreach (var (_, client) in _clients)
        {
            client.Dispose();
        }

        _clients.Clear();  
        GC.SuppressFinalize(this);
    }

    #endregion
}
