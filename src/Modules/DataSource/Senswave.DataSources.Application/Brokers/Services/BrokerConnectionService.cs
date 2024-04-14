using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Application.Brokers.Factories;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Models;
using Senswave.DataSources.Domain.Brokers.Services;
using Senswave.Shared.Resulting;
using System.Collections.Concurrent;

namespace Senswave.DataSources.Application.Brokers.Services;

public class BrokerConnectionService(BrokerConnectionFactory factory, ILogger<BrokerConnectionService> logger) 
    : IBrokerConnectionService
{
    private ConcurrentDictionary<Guid, IBrokerConnection> Connections { get; } = new();

    public async Task CreateConnection(Broker broker)
    {
        if (Connections.ContainsKey(broker.Id))
        {
            logger.LogWarning("Connection with id {brokerId} already exists", broker.Id);
        }

        var connection = factory.CreateBrokerConnection(broker.Id);

        Connections.AddOrUpdate(broker.Id, connection, (key, value) => connection);

        await connection.Start(broker.BrokerInfo, broker.BrokerCredentials);
    }

    public async Task CreateConnection(Broker broker, IList<Subscribtion> subscribtions)
    {
        if (Connections.ContainsKey(broker.Id))
        {
            logger.LogWarning("Connection with id {brokerId} already exists", broker.Id);
        }

        var connection = factory.CreateBrokerConnection(broker.Id);

        Connections.AddOrUpdate(broker.Id, connection, (key, value) => connection);

        await connection.Start(broker.BrokerInfo, broker.BrokerCredentials);

        foreach (var subscribtion in subscribtions)
        {
            await connection.Subscribe(subscribtion.ControlId, subscribtion.Topic);
        }
    }

    public IResult<IBrokerConnection> GetConnection(Guid brokerId)
    {
        if (!Connections.TryGetValue(brokerId, out var connection))
        {
            logger.LogWarning("Connection with id {brokerId} is not established", brokerId);
            return Result<IBrokerConnection>.Failure([]);
        }

        return Result<IBrokerConnection>.Success(connection);
    }

    public async Task RemoveConnection(Guid brokerId)
    {
        if (!Connections.Remove(brokerId, out var connection))
        {
            logger.LogWarning("Connection with id {brokerId} is not established", brokerId);
        }

        await connection?.Stop()!;
    }

    public async Task UpdateConnection(Broker broker)
    {
        if (!Connections.TryGetValue(broker.Id, out var connection))
        {
            logger.LogWarning("Connection with id {brokerId} is not established", broker.Id);
            return;
        }

        await connection.Stop();
        await connection.Start(broker.BrokerInfo, broker.BrokerCredentials);
    }
}
