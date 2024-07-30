using Senswave.Abstractions.Queries;

namespace Senswave.DataSources.Application.Brokers.Features.GetClient;

public class GetClientStateQuery : IQuery<GetClientStateModel>
{
    public Guid BrokerId { get; set; }
    public Guid UserId { get; set; }
}
