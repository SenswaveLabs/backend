using Senswave.Homes.Application.Homes.Models;

namespace Senswave.Homes.Application.Homes.Features.GetHomeV2;

public class GetHomeV2Query : IQuery<GetHomeModel>
{
    public Guid UserId { get; set; } = Guid.Empty;

    public Guid HomeId { get; set; } = Guid.Empty;
}
