using Senswave.Abstractions.Queries;

namespace Senswave.DataSources.Application.Brokers.Features.GetClientState;

public class GetClientStateQuery : IQuery<GetClientStateModel>
{
    public Guid BrokerId { get; set; }
    public Guid UserId { get; set; }
}
