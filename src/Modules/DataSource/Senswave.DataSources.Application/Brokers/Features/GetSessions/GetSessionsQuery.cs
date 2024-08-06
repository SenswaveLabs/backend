using Senswave.Abstractions.Queries;
using Senswave.DataSources.Domain.Brokers.Entities;

namespace Senswave.DataSources.Application.Brokers.Features.GetSessions;

public class GetSessionsQuery : IPagedQuery<IEnumerable<Session>>
{
    public int Page { get; set; }
    public int Size { get; set; }
    public Guid BrokerId { get; set; }
    public Guid UserId { get; set; }
}
