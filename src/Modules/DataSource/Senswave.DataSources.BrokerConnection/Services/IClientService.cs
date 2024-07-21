using Senswave.Abstractions.Resulting;
using Senswave.DataSources.BrokerConnection.Clients;

namespace Senswave.DataSources.BrokerConnection.Services;

public interface IClientService
{
    Task<IResult> AddAndStartConnection(Guid id); // TODO Fields
    Task<IResult<IClient>> StopAndRemoveConnection(Guid id);
    IResult<IClient> GetConnection(Guid id);
    bool ConnectionExists(Guid id);
}
