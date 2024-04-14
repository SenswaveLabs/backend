using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Models;

namespace Senswave.DataSources.Domain.Brokers.Services;

public interface IBrokerConnectionService
{
    Task CreateConnection(Broker broker); 
    Task CreateConnection(Broker broker, IList<Subscribtion> subscribtions);
    Task RemoveConnection(Guid brokerId);
    Task UpdateConnection(Broker broker);
    IResult<IBrokerConnection> GetConnection(Guid brokerId);
}
