using Senswave.Abstractions.Resulting;
using Senswave.DataSources.BrokerConnection.Features.Start;
using Senswave.DataSources.Domain.Brokers.Clients.Entities;

namespace Senswave.DataSources.BrokerConnection.Services;

public interface IClientService
{
    IResult<Guid> StopClient(Guid brokerId);
    Task<IResult> StartClient(StartClientModel model, CancellationToken cancellation);
    IResult<IClient> GetClient(Guid brokerId);
    IResult<List<Guid>> GetClientIds();

    Task<IResult> PublishToClient(Guid brokerId, string topic, string payload, CancellationToken cancellationToken);
    Task<IResult> SubscribeTopicForClient(Guid brokerId, string topic, CancellationToken cancellationToken);
    Task<IResult> UnsubscribeTopicFromClient(Guid brokerId, string topic, CancellationToken cancellationToken);
    Task<IResult> RestartClient(Guid brokerId, CancellationToken cancellationToken);
}
