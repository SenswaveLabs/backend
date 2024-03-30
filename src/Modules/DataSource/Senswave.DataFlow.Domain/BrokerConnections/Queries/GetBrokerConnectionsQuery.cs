using Senswave.Abstractions.Queries;
using Senswave.DataSource.Domain.Connections.Entities;

namespace Senswave.DataSource.Domain.Connections.Queries;

public class GetBrokerConnectionsQuery : IPagedQuery<IEnumerable<BrokerConnection>>
{
    public int Page { get; set; }
    public int Size { get; set; }
    public string UserId { get; set; } = string.Empty;
}
