using Senswave.DataSources.Application.Connection.Factories;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.ValueObjects;
using Senswave.DataSources.Domain.Connection.Clients;
using Senswave.DataSources.Domain.Connection.Services;
using System.Collections.Concurrent;

namespace Senswave.DataSources.Application.Connection.Services;

public class ConnectionServicesManager(ConnectionClientFactory factory, ILogger<ConnectionServicesManager> logger) : IConnectionClientService
{
    private ConcurrentDictionary<Guid, IConnectionClient> Connections { get; } = new();

    public async Task<IResult> AddAndStartConnection(Guid id, 
        BrokerInfo broker,
        string username,
        string password,  
        IList<Subscribtion> subscribtions)
    {
        if (Connections.ContainsKey(id))
        {
            logger.LogWarning("[CSM][{id}] Connection already exists.", id);
            return Result.Failure([]);
        }

        var connection = factory.CreateBrokerConnection(id);

        await connection.Start(broker, username, password, subscribtions);

        var isAdded = Connections.TryAdd(connection.Id, connection);

        if (isAdded)
            return Result.Success();

        logger.LogError("[CSM][{id}] Connection with was not added to connection list.", connection.Id);
        await connection.Stop();

        return Result.Failure([]);
    }

    public async Task<IResult<IConnectionClient>> StopAndRemoveConnection(Guid id)
    {
        if (!Connections.TryGetValue(id, out var connection))
        {
            logger.LogWarning("[CSM][{id}] Connection not found.", id);
            return Result<IConnectionClient>.Failure([]);
        }

        await connection.Stop();

        if (Connections.Remove(id, out var _))
            return Result<IConnectionClient>.Success(connection);
        
        logger.LogWarning("[CSM][{id}] Connection was not removed.", id);
        return Result<IConnectionClient>.Failure([]);
    }

    public bool ConnectionExists(Guid id) => Connections.ContainsKey(id);

    public IResult<IConnectionClient> GetConnection(Guid brokerId)
    {
        if (!Connections.TryGetValue(brokerId, out var connection))
        {
            logger.LogWarning("[CSM][{id}] Connection not found.", brokerId);
            return Result<IConnectionClient>.Failure([]);
        }

        return Result<IConnectionClient>.Success(connection);
    }
}
