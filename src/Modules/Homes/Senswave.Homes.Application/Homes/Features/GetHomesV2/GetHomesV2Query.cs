using Senswave.Homes.Application.Homes.Models;

namespace Senswave.Homes.Application.Homes.Features.GetHomesV2;

public class GetHomesV2Query : IPagedQuery<IEnumerable<GetHomeModel>>
{
    public int Page { get; set; }
    public int Size { get; set; }
    public Guid UserId { get; set; } = Guid.Empty;
}
