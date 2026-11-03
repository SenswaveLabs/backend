using Senswave.DataSources.Domain.Brokers.Brokers.Entities;

namespace Senswave.DataSources.Application.Brokers.Brokers.Features.GetBrokersV2;

public class GetBrokersV2Query : IPagedQuery<IEnumerable<Broker>>
{
    public Guid UserId { get; set; } = Guid.Empty;
    public int Page { get; set; }
    public int Size { get; set; }
}
