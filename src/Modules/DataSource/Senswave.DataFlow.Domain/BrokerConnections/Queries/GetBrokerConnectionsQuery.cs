using Senswave.Abstractions.Queries;
using Senswave.DataSources.Domain.BrokerConnections.Entities;

namespace Senswave.DataSources.Domain.BrokerConnections.Queries;

public class GetBrokerConnectionsQuery : IPagedQuery<IEnumerable<BrokerConnection>>
{
    public int Page { get; set; }
    public int Size { get; set; }
    public string UserId { get; set; } = string.Empty;
}
