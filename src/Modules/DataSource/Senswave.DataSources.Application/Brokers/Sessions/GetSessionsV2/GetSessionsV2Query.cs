using Senswave.DataSources.Domain.Brokers.Sessions.Entities;

namespace Senswave.DataSources.Application.Brokers.Sessions.GetSessionsV2;

public class GetSessionsV2Query : IPagedQuery<IEnumerable<Session>>
{
    public Guid UserId { get; set; } = Guid.Empty;
    public Guid BrokerId { get; set; } = Guid.Empty;
    public int Page { get; set; }
    public int Size { get; set; }
}
