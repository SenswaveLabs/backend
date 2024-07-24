using Senswave.Abstractions.Resulting;
using Senswave.DataSources.BrokerConnection.Features.Start;

namespace Senswave.DataSources.BrokerConnection.Services;

public interface IClientService
{
    Task<IResult> PublishToClient(Guid brokerId, string topic, string payload, CancellationToken cancellationToken);
    Task<IResult> StartConnection(StartClientModel model, CancellationToken cancellation);
    IResult StopConnection(Guid brokerId);
    Task<IResult> SubscribeTopicFromClient(Guid brokerId, string topic, CancellationToken cancellationToken);
    Task<IResult> UnsubscribeTopicFromClient(Guid brokerId, string topic, CancellationToken cancellationToken);
}
