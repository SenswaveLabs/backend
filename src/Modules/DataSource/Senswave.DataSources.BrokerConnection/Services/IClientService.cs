using Senswave.Abstractions.Resulting;
using Senswave.DataSources.BrokerConnection.Clients;
using Senswave.DataSources.BrokerConnection.Features.Start;

namespace Senswave.DataSources.BrokerConnection.Services;

public interface IClientService
{
    IResult<Guid> StopClient(Guid brokerId);
    Task<IResult> StartClient(StartClientModel model, CancellationToken cancellation);
    IResult<IClient> GetClient(Guid brokerId);

    Task<IResult> PublishToClient(Guid brokerId, string topic, string payload, CancellationToken cancellationToken);
    Task<IResult> SubscribeTopicForClient(Guid brokerId, string topic, CancellationToken cancellationToken);
    Task<IResult> UnsubscribeTopicFromClient(Guid brokerId, string topic, CancellationToken cancellationToken);
    Task<IResult> RestartClient(Guid brokerId, CancellationToken cancellationToken);
}
