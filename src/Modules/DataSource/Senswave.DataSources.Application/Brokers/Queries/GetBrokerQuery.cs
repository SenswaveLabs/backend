using Senswave.Abstractions.Queries;

namespace Senswave.DataSources.Application.Brokers.Queries;

public class GetBrokerConnectionsQuery : IPagedQuery<IEnumerable<Domain.Brokers.Entities.Broker>>
{
    public int Page { get; set; }
    public int Size { get; set; }
    public string UserId { get; set; } = string.Empty;
}
