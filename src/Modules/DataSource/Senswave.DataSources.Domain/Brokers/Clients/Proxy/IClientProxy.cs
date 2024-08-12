using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Clients.Enums;

namespace Senswave.DataSources.Domain.Brokers.Clients.Proxy;

public interface IClientProxy
{
    /// <summary>
    /// By Working I mean that mqtt client was created.
    /// </summary>
    /// <param name="brokerId"></param>
    /// <returns></returns>
    Task<IResult> ClientExists(Guid brokerId, CancellationToken cancellationToken);

    Task<IResult<ClientState>> ClientState(Guid brokerId, CancellationToken cancellationToken);

    Task<IResult> Restart(Guid brokerId, CancellationToken cancellationToken);
    Task<IResult<Guid>> Stop(Guid brokerId, CancellationToken cancellationToken);
    Task<IResult> Start(Broker broker, Guid sessionId, string username, string password, CancellationToken cancellationToken);
    Task<IResult> PublishMessage(Guid brokerId, string payload, string topic, CancellationToken cancellationToken);
}
