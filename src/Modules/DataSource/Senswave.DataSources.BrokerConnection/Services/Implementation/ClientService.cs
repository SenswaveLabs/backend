using MassTransit.Mediator;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.BrokerConnection.Clients;
using Senswave.DataSources.BrokerConnection.Factories;
using Senswave.DataSources.BrokerConnection.Features.FinishClient;
using Senswave.DataSources.BrokerConnection.Features.Start;
using Senswave.Shared.Resulting;
using System.Collections.Concurrent;
using System.Threading;

namespace Senswave.DataSources.BrokerConnection.Services.Implementation;

public class ClientService(ILogger<ClientService> logger,
    IMediator mediator,
    ClientFactory clientFactory) : IClientService, IDisposable
{
    #region Errors

    private static Error ConnectionAlreadyExists => Error.Failure("ConnectionAlreadyExists");
    private static Error FailedToStartConnection => Error.Failure("FailedToStartConnection");

    private static Error ClientDoesNotExist => Error.Failure("ClientDoesNotExist");
    #endregion

    private readonly IDisposable _loggerScope = logger.BeginScope("[Client Service]")!;

    private readonly ConcurrentDictionary<Guid, IClient> _clients = new();

    public async Task<IResult> StartConnection(StartClientModel model, CancellationToken cancellation)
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

        var startResult = await client.Start(model.Username, model.Password, cancellation);

        if (startResult.IsFailure)
            return startResult;

        var isAdded = _clients.TryAdd(model.BrokerId, client);


        logger.LogDebug("[BrokerId: {brokerId}][SessionId: {sessionId}] Client starting and adding to collection.");

        if (isAdded)
            return Result.Success();

        logger.LogError("[BrokerId: {brokerId}][SessionId: {sessionId}] Connection with was not added to connection list.",
            model.BrokerId,
            model.SessionId);

        TerminateClient(client);
        
        return Result.Failure([FailedToStartConnection]);
    }

    public IResult StopConnection(Guid brokerId)
    {
        if (!_clients.TryRemove(brokerId, out var client))
        {
            logger.LogWarning("[BrokerId: {brokerId}] Broker client does not exists.", brokerId);
            return Result.Failure([ClientDoesNotExist]);
        }

        TerminateClient(client);

        return Result.Success();
    }

    public async Task<IResult> PublishToClient(Guid brokerId, string topic, string payload, CancellationToken cancellationToken)
    {
        if (!_clients.TryRemove(brokerId, out var client))
        {
            logger.LogWarning("[BrokerId: {brokerId}] Broker client does not exists.", brokerId);
            return Result.Failure([ClientDoesNotExist]);
        }

        return await client.Publish(topic, payload, cancellationToken);
    }

    public async Task<IResult> SubscribeTopicFromClient(Guid brokerId, string topic, CancellationToken cancellationToken)
    {
        if (!_clients.TryRemove(brokerId, out var client))
        {
            logger.LogWarning("[BrokerId: {brokerId}] Broker client does not exists.", brokerId);
            return Result.Failure([ClientDoesNotExist]);
        }

        return await client.Subscribe(topic, cancellationToken);
    }

    public async Task<IResult> UnsubscribeTopicFromClient(Guid brokerId, string topic, CancellationToken cancellationToken)
    {
        if (!_clients.TryRemove(brokerId, out var client))
        {
            logger.LogWarning("[BrokerId: {brokerId}] Broker client does not exists.", brokerId);
            return Result.Failure([ClientDoesNotExist]);
        }

        return await client.Unsubscribe(topic, cancellationToken);
    }

    #region Events

    private void TerminateClient(IClient client)
    {
        mediator.Send(new TerminateEvent
        {
            Client = client,
        });
    }

    #endregion

    #region IDisposable

    public void Dispose()
    {
        _loggerScope.Dispose();

        foreach (var (key, client) in _clients)
        {
            client.Dispose();
        }

        _clients.Clear();  
    }

    #endregion
}
