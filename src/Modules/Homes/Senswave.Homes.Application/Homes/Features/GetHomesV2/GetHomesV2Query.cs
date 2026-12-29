using Senswave.Homes.Application.Homes.Models;

namespace Senswave.Homes.Application.Homes.Features.GetHomesV2;

public class GetHomesV2Query : IPagedQuery<IEnumerable<HomeV2Model>>
{
    public int Page { get; set; }
    public int Size { get; set; }
    public Guid UserId { get; set; } = Guid.Empty;
}
