using Senswave.Abstractions.Queries;
using Senswave.Homes.Domain.Homes.Entities.Sharing;

namespace Senswave.Homes.Application.Homes.Features.GetHomeSharing;

public class GetHomeSharingQuery : IQuery<IList<HomeSharingDto>>
{
    public Guid UserId { get; set; } = Guid.Empty;

    public Guid HomeId { get; set; } = Guid.Empty;
}