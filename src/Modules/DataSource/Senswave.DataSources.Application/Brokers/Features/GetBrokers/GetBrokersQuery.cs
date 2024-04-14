using Senswave.Abstractions.Queries;
using Senswave.DataSources.Domain.Brokers.Entities;

namespace Senswave.DataSources.Application.Brokers.Features.GetBrokers;

public class GetBrokersQuery : IPagedQuery<IEnumerable<Broker>>
{
    public int Page { get; set; }
    public int Size { get; set; }
    public string UserId { get; set; } = string.Empty;
}
