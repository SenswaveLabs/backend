using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.ValueObjects;
using Senswave.DataSources.Domain.Connection.Clients;

namespace Senswave.DataSources.Domain.Connection.Services;

public interface IConnectionClientService
{
    Task<IResult> AddAndStartConnection(Guid id, BrokerInfo broker, string username, string password, IList<Subscribtion> subscribtions);
    Task<IResult<IConnectionClient>> StopAndRemoveConnection(Guid id);
    IResult<IConnectionClient> GetConnection(Guid id);
    bool ConnectionExists(Guid id);
}
